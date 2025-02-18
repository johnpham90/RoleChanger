using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.DirectoryServices.AccountManagement;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Azure.Security.KeyVault.Secrets;
using CDCEP;
using Microsoft.Crm.Sdk.Messages;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using Microsoft.Xrm.Tooling.Connector;

namespace RoleChanger
{
    public partial class Dashboard : Form
    {

        private static string serviceURL = "";

        private static string accessserviceURL = ConfigurationManager.AppSettings["serviceURL"];
        private static string KeyVaultURI = ConfigurationManager.AppSettings["KeyVaultURI"];
        private static string KeyVaultName = ConfigurationManager.AppSettings["KeyVaultName"];
        private static string clientID = ConfigurationManager.AppSettings["clientID"];
        private static string secret = "0kI8Q~sH5qs6LZBhdI0JHgkNd-hbKGvqwm.uNc--";//"use your secret here"; //dotfusecate your exe for security  


        private static CrmServiceClient crm365Service = null;
        private static CrmServiceClient crm365ServiceACCESS = null;
        private static string loggedinuserEmail = String.Empty;


        private static Guid UserID = Guid.Empty;
        public Dashboard()
        {
            InitializeComponent();

            //GetSecretFromKeyVault(KeyVaultURI, KeyVaultName);

            //below code was an attempt to have a common place for all access , later dropped the idea
            //crm365ServiceACCESS = new CrmServiceClient($@"AuthType=ClientSecret;url={accessserviceURL};ClientId={clientID};ClientSecret={secret}");
            //bool ready = crm365ServiceACCESS.IsReady;
            //var crm365ServicecontextContext = new CDCEPServiceContext(crm365ServiceACCESS);

            using (PrincipalContext context = new PrincipalContext(ContextType.Domain))
            {
                UserPrincipal user = UserPrincipal.Current;
                loggedinuserEmail = user.EmailAddress;
            }
           

        }

        private void Dashboard_Load(object sender, EventArgs e)
        {

            var appsettings = ConfigurationManager.AppSettings;
            foreach (var key in appsettings.AllKeys)
            {
                if (key.StartsWith("Env."))
                {
                    string displayValue = key.Substring(4);
                    cmbEnvironment.Items.Add(new KeyValuePair<string, string>(displayValue, appsettings[key]));
                }
            }

            cmbEnvironment.DisplayMember = "Key";
            cmbEnvironment.ValueMember = "Value";

        }
        private void GetSecretFromKeyVault (string KeyVaultURI,string KeyVaultName)
        {

          //var client = new SecretClient(new Uri(KeyVaultURI),new Default) //TBD you need a certificate based Keyvault access

        }
        private void BindEnvironment(string env)
        {

            var selectePair = (KeyValuePair<string, string>)cmbEnvironment.SelectedItem;
            serviceURL = selectePair.Value;

            crm365Service = new CrmServiceClient($@"AuthType=ClientSecret;url={serviceURL};ClientId={clientID};ClientSecret={secret}");
            bool ready = crm365Service.IsReady;
            var crm365Servicecontext = new CDCEPServiceContext(crm365Service);

            var bu = from b in crm365Servicecontext.BusinessUnitSet
                     select b;
            cmbBusinessUnit.DisplayMember = "name";
            cmbBusinessUnit.ValueMember = "id";
            cmbBusinessUnit.DataSource = bu.ToList();

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void BindRoles(Guid businessUnit)
        {

            string RoleFilter = ConfigurationManager.AppSettings["RoleFilter"];

            var crm365Servicecontext = new CDCEPServiceContext(crm365Service);
           
            if (RoleFilter == "OFF")
            {
                var  roles = from b in crm365Servicecontext.RoleSet
                            orderby b.Name
                            where  b.BusinessUnitId == new Microsoft.Xrm.Sdk.EntityReference("businessunit", businessUnit)
                            select b;

                cmbRoles.DisplayMember = "name";
                cmbRoles.ValueMember = "id";
                cmbRoles.DataSource = roles.ToList();
            }
            else
            {
                var  roles = from b in crm365Servicecontext.RoleSet
                            orderby b.Name
                            where (b.Name.Contains(RoleFilter) || b.Name.Contains("System Administrator")) && b.BusinessUnitId == new Microsoft.Xrm.Sdk.EntityReference("businessunit", businessUnit)
                            select b;

                cmbRoles.DisplayMember = "name";
                cmbRoles.ValueMember = "id";
                cmbRoles.DataSource = roles.ToList();
            }


        }
        private void BindTeams()
        {

            var crm365Servicecontext = new CDCEPServiceContext(crm365Service);
            var teams = from b in crm365Servicecontext.TeamSet
                        orderby b.Name

                        select b;

            lstTeam.DisplayMember = "name";
            lstTeam.ValueMember = "id";
            lstTeam.DataSource = teams.ToList();

        }
        private string GetuserInfo(Guid userid)
        {
            string info = "";
            var crm365Servicecontext = new CDCEPServiceContext(crm365Service);

            var user = (from u in crm365Servicecontext.SystemUserSet

                        where u.Id == userid
                        select u).FirstOrDefault();
            var bu = (from b in crm365Servicecontext.BusinessUnitSet

                      where b.Id == user.BusinessUnitId.Id
                      select b).FirstOrDefault();

            var roles = from b in crm365Servicecontext.SystemUserRolesSet
                        join a in crm365Servicecontext.RoleSet
                       on b.RoleId equals a.RoleId
                        where b.SystemUserId == user.Id
                        select a;

            var teams = from b in crm365Servicecontext.TeamMembershipSet
                        join a in crm365Servicecontext.TeamSet
                       on b.TeamId equals a.TeamId
                        where b.SystemUserId == user.Id
                        select a;

            info += user.FullName + Environment.NewLine;

            info += "---------------------- " + Environment.NewLine;
            info += "Business Unit - " + bu.Name + Environment.NewLine + Environment.NewLine;
            info += "Roles " + Environment.NewLine;
            info += "---------------------- " + Environment.NewLine;
            foreach (Role r in roles)
            {
                info += r.Name + Environment.NewLine;
            }

            info += Environment.NewLine + "Teams " + Environment.NewLine;
            info += "---------------------- " + Environment.NewLine;
            foreach (Team r in teams)
            {
                info += r.Name + Environment.NewLine;
            }

            return info;

        }
        private void LoadAuthorizedUsers(string env)
        {
            var crm365Servicecontext = new CDCEPServiceContext(crm365Service);
         //   var crm365ServicecontextContextACCESS = new CDCEPServiceContext(crm365ServiceACCESS);

            //logic to add autorized user. may get for a secured store
            List<string> authusers = new List<string>();
     

            //hard coded on purpose //use this if you dont use the  RoleChangerAccess table
            //var users = from u in crm365Servicecontext.SystemUserSet
            //            orderby u.FullName
            //            where (u.InternalEMailAddress == "Rivka.Binyamin@va.gov" || u.InternalEMailAddress == "christian.kroger@va.gov" || u.InternalEMailAddress == "antonio.amaral@va.gov" ||
            //            u.InternalEMailAddress == "Malhar.Desai@va.gov" || u.InternalEMailAddress == "kimberly.vanallen@va.gov" || u.InternalEMailAddress == "shiju.hameedkunju@va.gov")
            //            && u.InternalEMailAddress == loggedinuserEmail

           // var authusers1 = from x in crm365Servicecontext.new_RoleChangerAccessSet
                             //select x.new_AuthorisedUserEmail.ToList();
            

            if (crm365Service.ConnectedOrgFriendlyName != "VA MSP PreProd1 ")
            {
                var users = from u in crm365Servicecontext.SystemUserSet
                            join r in crm365Servicecontext.new_RoleChangerAccessSet
                            on u.InternalEMailAddress equals r.new_AuthorisedUserEmail
                            where u.InternalEMailAddress == loggedinuserEmail //restricts only the logged in user
                            select u;
                // where u.InternalEMailAddress  (Select loggedinuserEmail from crm365Servicecontext.new_RoleChangerAccessSet)
                // && u.new_AuthorisedUserEmail == loggedinuserEmail

                cmbUser.DisplayMember = "fullname";
                cmbUser.ValueMember = "id";
                cmbUser.DataSource = users.ToList();
            }
            else
            {
                var users = from u in crm365Servicecontext.SystemUserSet
                            where u.InternalEMailAddress == loggedinuserEmail //restricts only the logged in user
                            select u;
                // where u.InternalEMailAddress  (Select loggedinuserEmail from crm365Servicecontext.new_RoleChangerAccessSet)
                // && u.new_AuthorisedUserEmail == loggedinuserEmail

                cmbUser.DisplayMember = "fullname";
                cmbUser.ValueMember = "id";
                cmbUser.DataSource = users.ToList();
            }

                       
            



        }
        private void button1_Click(object sender, EventArgs e)
        {


        }

        private void cmbBusinessUnit_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cmbBusinessUnit.SelectedValue != null)
            {
                BindRoles(new Guid(cmbBusinessUnit.SelectedValue.ToString()));
                BindTeams();

            }
        }

        private void btnLoadEnvironment_Click(object sender, EventArgs e)
        {
            lblProgressLoadEnv.Visible = true;
            cmbBusinessUnit.DataSource = null;
            cmbRoles.DataSource = null;




            BindEnvironment(cmbEnvironment.Text);
            LoadAuthorizedUsers("all"); //TODO auth code based on environment
            lblProgressLoadEnv.Visible = false;
        }

        private void btnGrant_Click(object sender, EventArgs e)
        {
           try
           {
            lblProgressGrant.Text = "Working on it ..Please wait";
            lblProgressGrant.Visible = true;
            UserID = new Guid(cmbUser.SelectedValue.ToString()); //you can get rid the static userid as code improvemnet

            CrmServiceClient crm365Service = null;
            crm365Service = new CrmServiceClient($@"AuthType=ClientSecret;url={serviceURL};ClientId={clientID};ClientSecret={secret}");
            bool ready = crm365Service.IsReady;

            ////change it to some random business units to clear the role/ you can use dissaccociate to do it in the correct way
            //var crm365Servicecontext1 = new CDCEPServiceContext(crm365Service);
            //SetBusinessSystemUserRequest changeUserBURequest1 = new SetBusinessSystemUserRequest();
            //changeUserBURequest.BusinessId = (CDCEP.BusinessUnit)cmbBusinessUnit.Items[0]).BusinessUnitId;
            //changeUserBURequest.UserId = UserID;
            //changeUserBURequest.ReassignPrincipal = new EntityReference("systemuser", UserID);
            //crm365Service.Execute(changeUserBURequest1);


            var crm365Servicecontext = new CDCEPServiceContext(crm365Service);
            SetBusinessSystemUserRequest changeUserBURequest = new SetBusinessSystemUserRequest();
            changeUserBURequest.BusinessId = new Guid((cmbBusinessUnit.SelectedValue.ToString()));
            changeUserBURequest.UserId = UserID;
            changeUserBURequest.ReassignPrincipal = new EntityReference("systemuser", UserID);
            crm365Service.Execute(changeUserBURequest);

         

            //remove all existing roles



            //


            //crm365Service.Disassociate(
            //                    "systemuser",
            //                    UserID,
            //                    new Relationship("systemuserroles_association"),
            //                    new EntityReferenceCollection() { new EntityReference("role", new Guid(cmbRoles.SelectedValue.ToString())) });
            if (!chkKeepExistingRole.Checked)
                  RemoveAllRoles(UserID, crm365Service);
            crm365Service.Associate(
                                "systemuser",
                                UserID,
                                new Relationship("systemuserroles_association"),
                                new EntityReferenceCollection() { new EntityReference("role", new Guid(cmbRoles.SelectedValue.ToString())) });
            //lblProgressGrant.Visible = false;
            txtInfo.Text = GetuserInfo(new Guid(cmbUser.SelectedValue.ToString()));
            lblProgressGrant.Text = "Role Changed Successfully";
                // MessageBox.Show("Role Changed Successfully"); commented, avoiding an extra click


            }
            catch (Exception x)
            {
                lblProgressGrant.Visible = false;
                MessageBox.Show("hmmm ...Something is not right . Please see the instructions and try again" + x.ToString());
            }
        }

        //MISC BUTTON CODE ORIGINALLY CREATED FOR OMC Release 1.0.0.0.2.0
        private void button1_Click_1(object sender, EventArgs e)
        {
            CrmServiceClient crm365Service = null;
            crm365Service = new CrmServiceClient($@"AuthType=ClientSecret;url={serviceURL};ClientId={clientID};ClientSecret={secret}");
            bool ready = crm365Service.IsReady;

            ////change it to some random business units to clear the role/ you can use dissaccociate to do it in the correct way
            //var crm365Servicecontext1 = new CDCEPServiceContext(crm365Service);
            //SetBusinessSystemUserRequest changeUserBURequest1 = new SetBusinessSystemUserRequest();
            //changeUserBURequest.BusinessId = (CDCEP.BusinessUnit)cmbBusinessUnit.Items[0]).BusinessUnitId;
            //changeUserBURequest.UserId = UserID;
            //changeUserBURequest.ReassignPrincipal = new EntityReference("systemuser", UserID);
            //crm365Service.Execute(changeUserBURequest1);


            //var crm365Servicecontext = new CDCEPServiceContext(crm365Service);
            //SetBusinessSystemUserRequest changeUserBURequest = new SetBusinessSystemUserRequest();
            //changeUserBURequest.BusinessId = new Guid((cmbBusinessUnit.SelectedValue.ToString()));
            //changeUserBURequest.UserId = UserID;
            //changeUserBURequest.ReassignPrincipal = new EntityReference("systemuser", UserID);
            //crm365Service.Execute(changeUserBURequest);

            //for each user get convert names to systemuserid's and apply roles
            crm365Service.Associate(
                                "systemuser",
                                UserID,
                                new Relationship("systemuserroles_association"),
                                new EntityReferenceCollection() { new EntityReference("role", new Guid(cmbRoles.SelectedValue.ToString())) });
            //lblProgressGrant.Visible = false;
            txtInfo.Text = GetuserInfo(new Guid(cmbUser.SelectedValue.ToString()));
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            try
            {
                lblProgressGrant.Text = "Working on it ..Please wait";
                lblProgressGrant.Visible = true;
                UserID = new Guid(cmbUser.SelectedValue.ToString()); //you can get rid the static userid as code improvemnet

                CrmServiceClient crm365Service = null;
                crm365Service = new CrmServiceClient($@"AuthType=ClientSecret;url={serviceURL};ClientId={clientID};ClientSecret={secret}");
                bool ready = crm365Service.IsReady;

                ////change it to some random business units to clear the role/ you can use dissaccociate to do it in the correct way
                //var crm365Servicecontext1 = new CDCEPServiceContext(crm365Service);
                //SetBusinessSystemUserRequest changeUserBURequest1 = new SetBusinessSystemUserRequest();
                //changeUserBURequest.BusinessId = (CDCEP.BusinessUnit)cmbBusinessUnit.Items[0]).BusinessUnitId;
                //changeUserBURequest.UserId = UserID;
                //changeUserBURequest.ReassignPrincipal = new EntityReference("systemuser", UserID);
                //crm365Service.Execute(changeUserBURequest1);


                var crm365Servicecontext = new CDCEPServiceContext(crm365Service);
                SetBusinessSystemUserRequest changeUserBURequest = new SetBusinessSystemUserRequest();
                changeUserBURequest.BusinessId = new Guid((cmbBusinessUnit.SelectedValue.ToString()));
                changeUserBURequest.UserId = UserID;
                changeUserBURequest.ReassignPrincipal = new EntityReference("systemuser", UserID);
                crm365Service.Execute(changeUserBURequest);



                //remove all existing roles



                //


                crm365Service.Disassociate(
                                    "systemuser",
                                    UserID,
                                    new Relationship("systemuserroles_association"),
                                    new EntityReferenceCollection() { new EntityReference("role", new Guid(cmbRoles.SelectedValue.ToString())) });
                //if (!chkKeepExistingRole.Checked)
                //    RemoveAllRoles(UserID, crm365Service);
                //crm365Service.Associate(
                //                    "systemuser",
                //                    UserID,
                //                    new Relationship("systemuserroles_association"),
                //                    new EntityReferenceCollection() { new EntityReference("role", new Guid(cmbRoles.SelectedValue.ToString())) });
                ////lblProgressGrant.Visible = false;
                txtInfo.Text = GetuserInfo(new Guid(cmbUser.SelectedValue.ToString()));
                lblProgressGrant.Text = "Role Changed Successfully";



            }
            catch (Exception x)
            {
                lblProgressGrant.Visible = false;
                MessageBox.Show("hmmm ...Something is not right . Please see the instructions and try again" + x.ToString());
            }
        }

        private void RemoveAllRoles(Guid userid, CrmServiceClient _service)
        {

            QueryExpression qe = new QueryExpression("systemuserroles");
            qe.ColumnSet.AddColumns("systemuserid");
            qe.Criteria.AddCondition("systemuserid", ConditionOperator.Equal, userid);

            LinkEntity link1 = qe.AddLink("systemuser", "systemuserid", "systemuserid", JoinOperator.Inner);
            link1.Columns.AddColumns("fullname", "internalemailaddress");
            LinkEntity link = qe.AddLink("role", "roleid", "roleid", JoinOperator.Inner);
            link.Columns.AddColumns("roleid", "name");
            EntityCollection results = _service.RetrieveMultiple(qe);
            foreach (Entity Userrole in results.Entities)
            {


                crm365Service.Disassociate(
                                    "systemuser",
                                   userid,
                                    new Relationship("systemuserroles_association"),
                                    new EntityReferenceCollection() { new EntityReference("role", new Guid((Userrole.Attributes["role2.roleid"] as AliasedValue).Value.ToString())) });
                //Console.WriteLine("User Name : - " + (Userrole.Attributes["systemuser1.fullname"] as AliasedValue).Value.ToString());
                //Console.WriteLine("Email : - " + (Userrole.Attributes["systemuser1.internalemailaddress"] as AliasedValue).Value.ToString());
                //Console.WriteLine("RoleId : - " + (Userrole.Attributes["role2.roleid"] as AliasedValue).Value.ToString());
                //Console.WriteLine("Role Name : - " + (Userrole.Attributes["role2.name"] as AliasedValue).Value.ToString());

            }
        }

        private void btnAssignTeam_Click(object sender, EventArgs e)
        {

            if (lstTeam.SelectedValue.ToString() == "" || cmbUser.SelectedValue.ToString() == "")
                return; //be silent :) 
            try
            {
                lblProgressGrant.Visible = true;
                UserID = new Guid(cmbUser.SelectedValue.ToString()); //you can get rid the static userid as code improvemnet

                CrmServiceClient crm365Service = null;
                crm365Service = new CrmServiceClient($@"AuthType=ClientSecret;url={serviceURL};ClientId={clientID};ClientSecret={secret}");
                bool ready = crm365Service.IsReady;
                var crm365Servicecontext = new CDCEPServiceContext(crm365Service);

                AddMembersTeamRequest addTeamRequest = new AddMembersTeamRequest();

                addTeamRequest.TeamId = new Guid(lstTeam.SelectedValue.ToString());
                addTeamRequest.MemberIds = new[] { new Guid(cmbUser.SelectedValue.ToString()) };

                crm365Service.Execute(addTeamRequest);

                lblProgressGrant.Visible = false;
                MessageBox.Show("Added team to the user");
                txtInfo.Text = GetuserInfo(new Guid(cmbUser.SelectedValue.ToString()));
            }
            catch (Exception x)
            {
                lblProgressGrant.Visible = false;
                MessageBox.Show("hmmm ...Something is not quite right . Please see the instructions and try again:" + x);
            }
        }

        private void txtInfo_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtInfo.Text = GetuserInfo(new Guid(cmbUser.SelectedValue.ToString()));
        }

        private void lstTeam_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnUnassignTeam_Click(object sender, EventArgs e)
        {

            if (lstTeam.SelectedValue.ToString() == "" || cmbUser.SelectedValue.ToString() == "")
                return; //be silent :) 
            try
            {
                lblProgressGrant.Visible = true;
                UserID = new Guid(cmbUser.SelectedValue.ToString()); //you can get rid the static userid as code improvemnet

                CrmServiceClient crm365Service = null;
                crm365Service = new CrmServiceClient($@"AuthType=ClientSecret;url={serviceURL};ClientId={clientID};ClientSecret={secret}");
                bool ready = crm365Service.IsReady;
                var crm365Servicecontext = new CDCEPServiceContext(crm365Service);

                RemoveMembersTeamRequest removeTeamRequest = new RemoveMembersTeamRequest();

                removeTeamRequest.TeamId = new Guid(lstTeam.SelectedValue.ToString());
                removeTeamRequest.MemberIds = new[] { new Guid(cmbUser.SelectedValue.ToString()) };

                crm365Service.Execute(removeTeamRequest);

                lblProgressGrant.Visible = false;
                MessageBox.Show("Removed team to the user");
                txtInfo.Text = GetuserInfo(new Guid(cmbUser.SelectedValue.ToString()));
            }
            catch (Exception x)
            {
                lblProgressGrant.Visible = false;
                MessageBox.Show("hmmm ...Something is not quite right . Please see the instructions and try again");
            }
        }

     
    }
}


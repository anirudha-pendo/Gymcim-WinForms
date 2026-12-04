
using Gymcim.Business.Abstract;
using Gymcim.Business.DependencyResolvers.Ninject;
using Gymcim.Entities.Concrete;
using Gymcim.FormUI.Utilities;
using MetroFramework;
using Pendo.Desktop;
using System.Collections.Generic;

namespace Gymcim.FormUI.Views
{
    public partial class frmLogin : MetroFramework.Forms.MetroForm
    {
        IUserService userService;

        public frmLogin()
        {
            InitializeComponent();
            userService = InstanceFactory.GetInstance<IUserService>();
        }

        private void btnReset_Click(object sender, System.EventArgs e)
        {
            tbxEmail.Text = "";
            tbxPassword.Text = "";
        }

        private void btnLogin_Click(object sender, System.EventArgs e)
        {
            User user = userService.LoginWithEmailAndPassword(tbxEmail.Text.Trim(), tbxPassword.Text.Trim());
            if (user != null)
            {
                Session.currentUser = user;
                Session.currentGym = user.Gym;
                PendoSdk.Identify(user.UserID.ToString(), user.GymID.ToString(),
                    visitorMetadata: new Dictionary<string, object>
                    {
                        { "userId", user.UserID },
                        { "userName", user.UserName },
                        { "userMail", user.UserMail },
                        { "accessFlags", user.AccessFlags },
                        { "gymId", user.GymID }
                    },
                    accountMetadata: new Dictionary<string, object>
                    {
                        { "gymId", user.Gym.GymID },
                        { "gymName", user.Gym.GymName }
                    });

                // Track Event: sign-in result, sent before the home form opens
                PendoSdk.Track("login_completed", new Dictionary<string, object>
                {
                    { "success", true },
                    { "permission_flag_count", user.AccessFlags != null ? user.AccessFlags.Length : 0 }
                });
                NavigationTool.Open(this, new frmHome());
            }
            else
            {
                // Track Event: sign-in result when no user matches the entered credentials
                PendoSdk.Track("login_completed", new Dictionary<string, object>
                {
                    { "success", false }
                });
                MetroMessageBox.Show(this,
                    "Bu bilgilere ait bir kullanıcı bulunamadı.", 
                    "Hata!", 
                    System.Windows.Forms.MessageBoxButtons.OK, 
                    System.Windows.Forms.MessageBoxIcon.Error,
                    100);
            }
                
        }

        private void lbForgetPass_Click(object sender, System.EventArgs e)
        {
            MetroMessageBox.Show(this,
                    "Bu özellik aktif değil.",
                    "Uyarı!",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Information,
                    100);
        }
    }
}

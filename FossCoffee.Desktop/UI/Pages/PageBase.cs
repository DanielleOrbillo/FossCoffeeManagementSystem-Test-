using System.Windows.Forms;
using FossCoffee.Models;

namespace FossCoffee.UI.Pages
{
    public abstract class PageBase : UserControl
    {
        private readonly User currentUser;
        private readonly AppModule module;

        protected PageBase(User currentUser, AppModule module)
        {
            currentUser.Require(module);
            this.currentUser = currentUser;
            this.module = module;
            Dock = DockStyle.Fill;
            BackColor = Theme.Background;
            Font = Theme.Font();
        }

        protected User CurrentUser { get { return currentUser; } }
        public AppModule Module { get { return module; } }

        public abstract string Title { get; }
        public abstract string Subtitle { get; }

        public virtual void RefreshData()
        {
        }
    }
}

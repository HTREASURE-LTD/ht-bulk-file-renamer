using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace HTBulkFileRenamer.Tests
{
    [TestClass]
    public class HelpMenuTests
    {
        /// <summary>HTREASURE decision, December 2026: applications no longer show the Security Advisory History window.</summary>
        [TestMethod]
        public void Help_menu_has_a_plain_About_item_and_no_security_advisories()
        {
            List<string> texts = null;
            Exception failure = null;
            string realFolder = RenameHistory.DataDirectory, folder = Path.Combine(Path.GetTempPath(), "HTBulkFileRenamer.Tests", Guid.NewGuid().ToString("N"));
            RenameHistory.DataDirectory = folder;
            try
            {
                var thread = new Thread(() =>
                {
                    try
                    {
                        using (var form = new MainForm())
                        {
                            var help = form.MainMenuStrip.Items.OfType<ToolStripMenuItem>().Single(i => i.Text == "&Help");
                            texts = help.DropDownItems.OfType<ToolStripMenuItem>().Select(i => i.HasDropDownItems ? i.Text + " (submenu)" : i.Text).ToList();
                        }
                    }
                    catch (Exception ex) { failure = ex; }
                });
                thread.SetApartmentState(ApartmentState.STA);
                thread.Start();
                thread.Join();
            }
            finally
            {
                RenameHistory.DataDirectory = realFolder;
                if (Directory.Exists(folder)) Directory.Delete(folder, true);
            }
            Assert.IsNull(failure, failure?.ToString());
            CollectionAssert.AreEqual(new[] { "&About", "&Check for Updates", "&Licence Agreement" }, texts);
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;
using BunifuAnimatorNS;
using DesouXYZ.AMF;
using DesouXYZ.Forms;
using DesouXYZ.AMF.Services;
using DesouXYZ.AMF.Extensions;

namespace DesouXYZ
{
    public partial class MainFrm : Form
    {

        public AMFActorService actorService;
        public AMFGiftsService giftService;
        public AMFOs oService = new AMFOs("gb");
        public AMFUserServiceWeb userServiceWeb;
        public AMFUserSessionService userSessionService;
        public AMFMovieStarService movieStarService;
        public AMFActorServiceForWeb actorServiceWeb;
        public MobileService mobileService;
        public MultiplayerGamesService multiplayerGamesService;
        public QuestService questService;

        private int lastItemSelectedInven = 0;
        private int lastItemSelectedInvenColorSlots = 0;

        public MainFrm()
        {
            CheckForIllegalCrossThreadCalls = false;
            InitializeComponent();

            Guna.UI.Lib.GraphicsHelper.ShadowForm(this);
            Opacity = 0;
            timer1.Start();
        }

        private async void Timer1_Tick(object sender, EventArgs e)
        {
            if(Opacity >= 1)
            {
                Opacity = 1;
                timer1.Stop();
                PanelAnimator.ShowSync(loginPanel);
                backgroundWorker2.RunWorkerAsync();
                Server.sessionId = ".";
                await oService.CreateOsRefAsync();
            }
            else
                Opacity += 0.05;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            timer2.Start();
        }

        private void Timer2_Tick(object sender, EventArgs e)
        {
            if(Opacity <= 0)
            {
                Opacity = 0;
                timer2.Stop();
                Close();
                Application.Exit();
                Environment.Exit(1);
            }
            else
                Opacity -= 0.05;
        }

        private async void Guna2Button3_Click(object sender, EventArgs e)
        {
            if(guna2Button3.Text == "Login")
            {
                if (string.IsNullOrEmpty(user.Text) || string.IsNullOrEmpty(pass.Text) || server.Text == "Select Server")
                    MessageBox.Show("Please fill out all fields!", "DesouXYZ | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                else
                {
                    actorService = new AMFActorService(server.Text.Substring(0, 2));
                    giftService = new AMFGiftsService(server.Text.Substring(0, 2));
                    userServiceWeb = new AMFUserServiceWeb(server.Text.Substring(0, 2));
                    userSessionService = new AMFUserSessionService(server.Text.Substring(0, 2));
                    movieStarService = new AMFMovieStarService(server.Text.Substring(0, 2));
                    actorServiceWeb = new AMFActorServiceForWeb(server.Text.Substring(0, 2));
                    mobileService = new MobileService(server.Text.Substring(0, 2));
                    multiplayerGamesService = new MultiplayerGamesService(server.Text.Substring(0, 2));
                    questService = new QuestService(server.Text.Substring(0, 2));

                    user.ReadOnly = true;
                    pass.ReadOnly = true;
                    server.Enabled = false;
                    guna2Button3.Text = "Logging In...";
                    await userServiceWeb.LoginAsync(user.Text, pass.Text);

                    if(userServiceWeb.LoginCache != null && (string)userServiceWeb.LoginCache.loginStatus.status == "Success")
                    {
                        UserData.LoggedIn = true;
                        UserData.ActorName = user.Text;
                        UserData.ActorId = (long)userServiceWeb.LoginCache.loginStatus.actor.ActorId;
                        UserData.Fame = (int)userServiceWeb.LoginCache.loginStatus.actor.Fame;
                        UserData.Ticket = (string)userServiceWeb.LoginCache.loginStatus.ticket;

                        guna2Button3.Text = "Logout";
                        MessageBox.Show("Successfully logged in!", "DesouXYZ | Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        await mobileService.LoginEventAsync(UserData.ActorName, UserData.Ticket);
                        //await mobileService.GetUserGameStatusDataAsync(Server.NumberTypeConversion(UserData.ActorId), UserData.Ticket);
                        await movieStarService.GetPagedActorClothesByCategoriesAsync(Server.NumberTypeConversion(UserData.ActorId));
                        await giftService.GetGiftsNewPagedAsync(Server.NumberTypeConversion(UserData.ActorId), UserData.Ticket);

                        RefreshInventory();
                        RefreshGifts();
                        PanelAnimator.HideSync(defPanel);
                        imageColorReplacer.Image = await Server.GetPlayerProfileAsync(server.Text.Substring(0, 2), UserData.ActorId.ToString());
                        profilePic.Image = imageColorReplacer.Replace();
                        PanelAnimator.ShowSync(profPanel);
                    }
                    else
                    {
                        user.ReadOnly = false;
                        pass.ReadOnly = false;
                        server.Enabled = true;
                        guna2Button3.Text = "Login";
                        MessageBox.Show("Username/password is incrrect, or account is banned!", "DesouXYZ | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else if(guna2Button3.Text == "Logout")
            {
                UserData.LoggedIn = false;
                PanelAnimator.HideSync(profPanel);
                profilePic.Image = null;
                profilePic.Refresh();
                user.ReadOnly = false;
                pass.ReadOnly = false;
                server.Enabled = true;
                guna2Button3.Text = "Login";
                PanelAnimator.ShowSync(defPanel);
                colorCodesTxt.Text = "";
                MessageBox.Show("Successfully logged out!", "DesouXYZ | Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BackgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            while(string.IsNullOrEmpty(Server.sessionId)) { }
        }

        private void BackgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            guna2Button3.Text = "Login";
            backgroundWorker2.RunWorkerAsync();
        }

        private void Guna2Button1_Click(object sender, EventArgs e)
        {
            if(guna2Button1.Checked)
            {
                if(UserData.LoggedIn)
                    PanelAnimator.HideSync(recolorPanel);
                else
                    PanelAnimator.HideSync(waitPanel);

                PanelAnimator.ShowSync(loginPanel);
            }
        }

        private void Guna2Button2_Click(object sender, EventArgs e)
        {
            if(guna2Button2.Checked)
            {
                PanelAnimator.HideSync(loginPanel);
                
                if(UserData.LoggedIn)
                    PanelAnimator.ShowSync(recolorPanel);
                else
                    PanelAnimator.ShowSync(waitPanel);
            }
        }

        private async void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.H && e.Control)
                MessageBox.Show("Keystrokes:\n\n- CTRL + H: Help\n- CTRL + R: Refresh Gifts & Inventory (When Logged In)\n- ALT + X: Detect Hex Color Via MousePointer (At Color Selection)\n- ESC: Close The ColorPickerBox or SessionSetterBox\n- ALT + S: Set A Custom SessionID", "DesouXYZ | Help", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else if (e.KeyCode == Keys.S && e.Alt)
            {
                new PopupEffect.transparentBg(this.FindForm(), new SesssionSetterBox());

                if (MessageBox.Show("Would you like to test of the sessionID you entered is valid?", "DesouXYZ | Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    // testing entered session ID
                    var testId = new AMFMovieStarService("gb");
                    await testId.GetPagedActorClothesByCategoriesAsync(Server.NumberTypeConversion(1)); // test with admin account (MovieStarPlanet)

                    // session ID is invalid
                    if (testId.InventoryCache == null)
                        MessageBox.Show("SessionID entered seems to be invalid. Please try entering another one!", "DesouXYZ | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    else
                        guna2Button3.Text = (guna2Button3.Text.Contains("ALT") ? "Login" : guna2Button3.Text);
                }
                else
                    guna2Button3.Text = (guna2Button3.Text.Contains("ALT") ? "Login" : guna2Button3.Text);
            }
            else if (e.KeyCode == Keys.R && e.Control && UserData.LoggedIn)
            {
                await movieStarService.GetPagedActorClothesByCategoriesAsync(Server.NumberTypeConversion(UserData.ActorId));
                await giftService.GetGiftsNewPagedAsync(Server.NumberTypeConversion(UserData.ActorId), UserData.Ticket);
                RefreshInventory();
                RefreshGifts();
            }
            else if (e.KeyCode == Keys.Q && e.Control && UserData.LoggedIn)
            //await questService.ClaimRewardForClientAsync(Server.NumberTypeConversion(UserData.ActorId), 855, UserData.Ticket);
            {
                for(int i = 0; i < 3; i++)
                {
                    await multiplayerGamesService.GiveMultiplayerEarningsAsync(Server.NumberTypeConversion(UserData.ActorId), UserData.Ticket);
                    Thread.Sleep(500);
                }
            }
            //await mobileService.RequestAwardAsync(Server.NumberTypeConversion(UserData.ActorId), UserData.Ticket);
            /*{
                await mobileService.GetUserGameStatusDataAsync(Server.NumberTypeConversion(UserData.ActorId), UserData.Ticket);
                Thread.Sleep(1200);
                await mobileService.AddUserGamePointsAsync(Server.NumberTypeConversion(UserData.ActorId), (UserData.Fame + 15), 30, UserData.Ticket);
                Thread.Sleep(500);
                await mobileService.RequestAwardAsync(Server.NumberTypeConversion(UserData.ActorId), UserData.Ticket);
            }*/
                //await giftService.GiveGiftAsync(Server.NumberTypeConversion(UserData.ActorId), 61515992, Server.NumberTypeConversion((long)movieStarService.InventoryCache.items[0].ActorClothesRelId), UserData.Ticket);
        }

        private void Guna2RadioButton1_CheckedChanged(object sender, EventArgs e)
        {
            PanelAnimator.HideSync(giftPanel);
            PanelAnimator.ShowSync(invenPanel);
        }

        private void Guna2RadioButton2_CheckedChanged(object sender, EventArgs e)
        {
            PanelAnimator.HideSync(invenPanel);
            PanelAnimator.ShowSync(giftPanel);
        }

        private void RefreshInventory()
        {
            try
            {
                if(UserData.LoggedIn)
                {
                    invenBox.Items.Clear();

                    if(movieStarService.InventoryCache != null)
                    {
                        invenBox.Items.Add("Select Item (Refresh: CTRL + R)");

                        foreach(var item in movieStarService.InventoryCache.items)
                            invenBox.Items.Add((string)item.Cloth.Name + " | " + (string)item.ActorClothesRelId);
                    }
                    else
                        invenBox.Items.Add("No Items (Refresh: CTRL + R)");

                    invenBox.SelectedIndex = 0;
                }
            }
            catch(Exception) { MessageBox.Show("Could not refresh inventory.", "DesouXYZ | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void RefreshGifts()
        {
            try
            {
                if(UserData.LoggedIn)
                {
                    giftsBox.Items.Clear();

                    if(giftService.GiftsCache != null)
                    {
                        giftsBox.Items.Add("Select Gift (Refresh: CTRL + R)");

                        foreach(var item in giftService.GiftsCache.items)
                            giftsBox.Items.Add("From: " + (string)item.Giver.Name + " | " + (string)item.actorClothesRelId);
                    }
                    else
                        giftsBox.Items.Add("No Gifts (Refresh: CTRL + R)");

                    giftsBox.SelectedIndex = 0;
                }
            }
            catch (Exception) { MessageBox.Show("Could not refresh gifts.", "DesouXYZ | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void ResetColorButtons()
        {
            colorSlot1.Visible = false;
            colorSlot2.Visible = false;
            colorSlot3.Visible = false;
            colorSlot4.Visible = false;
            colorSlot5.Visible = false;
        }

        private string GetColorCodesFromButtons()
        {
            string colorCodes = "";

            foreach(Guna.UI2.WinForms.Guna2CircleButton circleButton in palettePanel.Controls.OfType<Guna.UI2.WinForms.Guna2CircleButton>())
            {
                for (int i = 0; i < lastItemSelectedInvenColorSlots; i++)
                    if (circleButton.Name == "colorSlot" + (i + 1).ToString() && circleButton.Visible)
                        colorCodes += "0x" + ColorConverter.GetHexFromColor(circleButton.FillColor) + ",";
            }

            return colorCodes.Substring(0, colorCodes.Length - 1);
        }

        private bool CheckValidColorCodes()
        {
            if(colorCodesTxt.Text.Contains(","))
            {
                foreach(var color in colorCodesTxt.Text.Split(','))
                    if(!ColorConverter.IsHexColor(color) && !color.Contains("skincolor"))
                        return false;

                return true;
            }
            else if(!ColorConverter.IsHexColor(colorCodesTxt.Text) && !colorCodesTxt.Text.Contains("skincolor"))
                return false;
            else
                return true;
        }

        private bool CheckValidColorCodes2()
        {
            if (colorCodesTxt2.Text.Contains(","))
            {
                foreach (var color in colorCodesTxt2.Text.Split(','))
                    if (!ColorConverter.IsHexColor(color) && !color.Contains("skincolor"))
                        return false;

                return true;
            }
            else if (!ColorConverter.IsHexColor(colorCodesTxt2.Text) && !colorCodesTxt2.Text.Contains("skincolor"))
                return false;
            else
                return true;
        }

        private void ColorSlot1_Click(object sender, EventArgs e)
        {
            ColorPickerBox picker = new ColorPickerBox();
            new PopupEffect.transparentBg(this.FindForm(), picker);
            colorSlot1.FillColor = (picker.ColorCode == "" ? ColorConverter.GetColorFromHex("#FFFFFF") : ColorConverter.GetColorFromHex("#" + picker.ColorCode));
        }

        private void ColorSlot2_Click(object sender, EventArgs e)
        {
            ColorPickerBox picker = new ColorPickerBox();
            new PopupEffect.transparentBg(this.FindForm(), picker);
            colorSlot2.FillColor = (picker.ColorCode == "" ? ColorConverter.GetColorFromHex("#FFFFFF") : ColorConverter.GetColorFromHex("#" + picker.ColorCode));
        }

        private void ColorSlot3_Click(object sender, EventArgs e)
        {
            ColorPickerBox picker = new ColorPickerBox();
            new PopupEffect.transparentBg(this.FindForm(), picker);
            colorSlot3.FillColor = (picker.ColorCode == "" ? ColorConverter.GetColorFromHex("#FFFFFF") : ColorConverter.GetColorFromHex("#" + picker.ColorCode));
        }

        private void ColorSlot4_Click(object sender, EventArgs e)
        {
            ColorPickerBox picker = new ColorPickerBox();
            new PopupEffect.transparentBg(this.FindForm(), picker);
            colorSlot4.FillColor = (picker.ColorCode == "" ? ColorConverter.GetColorFromHex("#FFFFFF") : ColorConverter.GetColorFromHex("#" + picker.ColorCode));
        }

        private void ColorSlot5_Click(object sender, EventArgs e)
        {
            ColorPickerBox picker = new ColorPickerBox();
            new PopupEffect.transparentBg(this.FindForm(), picker);
            colorSlot5.FillColor = (picker.ColorCode == "" ? ColorConverter.GetColorFromHex("#FFFFFF") : ColorConverter.GetColorFromHex("#" + picker.ColorCode));
        }

        private void InvenBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(UserData.LoggedIn && invenBox.SelectedIndex > 0)
            {
                int colorSlots = Server.GetColorSlotsAmount((string)movieStarService.InventoryCache.items[invenBox.SelectedIndex - 1].Cloth.ColorScheme);
                string[] colorCodes = Server.GetDefaultColors((string)movieStarService.InventoryCache.items[invenBox.SelectedIndex - 1].Cloth.ColorScheme);

                if(colorSlots > 0 && colorCodes.Count() > 0 && lastItemSelectedInven != invenBox.SelectedIndex)
                {
                    lastItemSelectedInven = invenBox.SelectedIndex;
                    lastItemSelectedInvenColorSlots = colorSlots;
                    PanelAnimator.HideSync(colorsPanel);
                    PanelAnimator.HideSync(palettePanel);
                    ResetColorButtons();

                    foreach(Guna.UI2.WinForms.Guna2CircleButton circleButton in palettePanel.Controls.OfType<Guna.UI2.WinForms.Guna2CircleButton>())
                    {
                        for(int i = 0; i < colorSlots; i++)
                            if(circleButton.Name == "colorSlot" + (i + 1).ToString())
                            {
                                circleButton.FillColor = ColorConverter.GetColorFromHex(colorCodes[i].Replace("0x", "#").ToUpper());
                                circleButton.Visible = true;
                            }
                    }

                    PanelAnimator.ShowSync(palettePanel);
                    colorCodesTxt.Text = "0xFFFFFF";
                }
                else if(colorSlots <= 0 && colorCodes.Count() <= 0 && lastItemSelectedInven != invenBox.SelectedIndex)
                {
                    lastItemSelectedInven = invenBox.SelectedIndex;
                    lastItemSelectedInvenColorSlots = 0;
                    PanelAnimator.HideSync(palettePanel);
                    ResetColorButtons();
                    PanelAnimator.HideSync(rclrBtn2);
                    colorCodesTxt.Text = "";
                    PanelAnimator.ShowSync(colorsPanel);
                }
            }
            else if(invenBox.SelectedIndex == 0)
            {
                lastItemSelectedInven = invenBox.SelectedIndex;
                lastItemSelectedInvenColorSlots = 0;
                PanelAnimator.HideSync(palettePanel);
                ResetColorButtons();
                PanelAnimator.HideSync(rclrBtn2);
                colorCodesTxt.Text = "";
            }
        }

        private void ColorCodes_TextChanged(object sender, EventArgs e)
        {
            if(CheckValidColorCodes() && colorCodesTxt.Text.Length >= 8)
                PanelAnimator.ShowSync(rclrBtn);
            else
                PanelAnimator.HideSync(rclrBtn);
        }

        private async void RclrBtn_Click(object sender, EventArgs e)
        {
            if(rclrBtn.Text == "Recolor Item")
            {
                rclrBtn.Text = "Recoloring...";

                if (colorsPanel.Visible || (string)movieStarService.InventoryCache.items[invenBox.SelectedIndex - 1].Cloth.ColorScheme == "")
                {
                    if (string.IsNullOrEmpty(colorCodesTxt.Text) || !CheckValidColorCodes() || colorCodesTxt.Text.Length < 8)
                        MessageBox.Show("Please enter valid hex color codes!", "DesouXYZ | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    else if (Server.ItemExists((string)movieStarService.InventoryCache.items[invenBox.SelectedIndex - 1].Cloth.Name, (string)movieStarService.InventoryCache.items[invenBox.SelectedIndex - 1].ActorClothesRelId, movieStarService.InventoryCache.items))
                        MessageBox.Show("Seems like there's a similar item to the one you're currently trying to recolor. This could lead to the item not being able to be recolored, but instead recolor another item. Please move this item to another account to recolor it!", "DesouXYZ | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    else if (await actorServiceWeb.SetColorOnActorItemAsync(Server.NumberTypeConversion(UserData.ActorId), (string)movieStarService.InventoryCache.items[invenBox.SelectedIndex - 1].Cloth.SWF, (int)movieStarService.InventoryCache.items[invenBox.SelectedIndex - 1].Cloth.ClothesId, (int)movieStarService.InventoryCache.items[invenBox.SelectedIndex - 1].Cloth.ClothesCategoryId, colorCodesTxt.Text, UserData.Ticket))
                        MessageBox.Show("Successfully recolored your item! Please refresh your inventory :D", "DesouXYZ | Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    else
                        MessageBox.Show("There was an issue with recoloring your item. Please be sure that there is no similar item in your inventory (Refresh: CTRL + R), color codes are entered correctly (Ex: 0xFFFFFF), etc.", "DesouXYZ | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (string.IsNullOrEmpty(colorCodesTxt.Text) || !CheckValidColorCodes() || colorCodesTxt.Text.Length < 8)
                    MessageBox.Show("Please enter valid hex color codes!", "DesouXYZ | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                else if (Server.ItemExists((string)movieStarService.InventoryCache.items[invenBox.SelectedIndex - 1].Cloth.Name, (string)movieStarService.InventoryCache.items[invenBox.SelectedIndex - 1].ActorClothesRelId, movieStarService.InventoryCache.items))
                    MessageBox.Show("Seems like there's a similar item to the one you're currently trying to recolor. This could lead to the item not being able to be recolored, but instead recolor another item. Please move this item to another account to recolor it!", "DesouXYZ | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                else if (await actorServiceWeb.SetColorOnActorItemAsync(Server.NumberTypeConversion(UserData.ActorId), (string)movieStarService.InventoryCache.items[invenBox.SelectedIndex - 1].Cloth.SWF, (int)movieStarService.InventoryCache.items[invenBox.SelectedIndex - 1].Cloth.ClothesId, (int)movieStarService.InventoryCache.items[invenBox.SelectedIndex - 1].Cloth.ClothesCategoryId, GetColorCodesFromButtons(), UserData.Ticket))
                    MessageBox.Show("Successfully recolored your item! Please refresh your inventory :D", "DesouXYZ | Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("There was an issue with recoloring your item. Please be sure that there is no similar item in your inventory (Refresh: CTRL + R), color codes are entered correctly (Ex: 0xFFFFFF), etc.", "DesouXYZ | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                rclrBtn.Text = "Recolor Item";
            }
        }

        private void GiftsBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(UserData.LoggedIn && giftsBox.SelectedIndex > 0)
                PanelAnimator.ShowSync(colorPanel2);
            else if(giftsBox.SelectedIndex == 0)
            {
                PanelAnimator.HideSync(colorPanel2);
                PanelAnimator.HideSync(rtnGiftBox);
                PanelAnimator.HideSync(rclrBtn2);
                colorCodesTxt2.Text = "";
            }
        }

        private void ColorCodesTxt2_TextChanged(object sender, EventArgs e)
        {
            if(CheckValidColorCodes2() && colorCodesTxt2.Text.Length >= 8)
            {
                PanelAnimator.ShowSync(rtnGiftBox);
                PanelAnimator.ShowSync(rclrBtn2);
            }
            else
            {
                PanelAnimator.HideSync(rtnGiftBox);
                PanelAnimator.HideSync(rclrBtn2);
            }
        }

        private async void RclrBtn2_Click(object sender, EventArgs e)
        {
            if(rclrBtn2.Text == "Open Gift & Recolor Item")
            {
                rclrBtn2.Text = "Opening...";

                if (string.IsNullOrEmpty(colorCodesTxt2.Text) || !CheckValidColorCodes2() || colorCodesTxt2.Text.Length < 8)
                    MessageBox.Show("Please enter valid hex color codes!", "DesouXYZ | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                else
                {
                    await movieStarService.GetActorClothesRelAsync(Server.NumberTypeConversion((long)giftService.GiftsCache.items[giftsBox.SelectedIndex - 1].actorClothesRelId));

                    if (Server.ItemExists((string)movieStarService.ItemCache.Cloth.Name, (string)giftService.GiftsCache.items[giftsBox.SelectedIndex - 1].actorClothesRelId, movieStarService.InventoryCache.items))
                        MessageBox.Show("Seems like there's a similar item to the one you're currently trying to recolor. This could lead to the item not being able to be recolored, but instead recolor another item. Please move this item to another account to recolor it!", "DesouXYZ | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    else
                    {
                        await giftService.OpenGiftAsync(Server.NumberTypeConversion(UserData.ActorId), Server.NumberTypeConversion((long)giftService.GiftsCache.items[giftsBox.SelectedIndex - 1].GiftId), UserData.Ticket);

                        if (giftService.OpenGiftsCache != null)
                        {
                            rclrBtn2.Text = "Recoloring...";

                            if (await actorServiceWeb.SetColorOnActorItemAsync(Server.NumberTypeConversion(UserData.ActorId), (string)giftService.OpenGiftsCache.Cloth.SWF, 0, (int)giftService.OpenGiftsCache.Cloth.ClothesCategoryId, colorCodesTxt2.Text, UserData.Ticket))
                            {
                                if (rtnGiftBox.Checked)
                                    if (await giftService.GiveGiftAsync(Server.NumberTypeConversion(UserData.ActorId), Server.NumberTypeConversion((long)giftService.GiftsCache.items[giftsBox.SelectedIndex - 1].GiverId), Server.NumberTypeConversion((long)giftService.GiftsCache.items[giftsBox.SelectedIndex - 1].actorClothesRelId), UserData.Ticket))
                                    {
                                        MessageBox.Show("Successfully recolored your item and returned to " + (string)giftService.GiftsCache.items[giftsBox.SelectedIndex - 1].Giver.Name + "! Please refresh your inventory :D", "DesouXYZ | Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                        rclrBtn2.Text = "Open Gift & Recolor Item";
                                        rtnGiftBox.Checked = false;
                                        return;
                                    }

                                MessageBox.Show("Successfully recolored your item! Please refresh your inventory :D", "DesouXYZ | Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                                MessageBox.Show("There was an issue with recoloring your item. Please be sure that there is no similar item in your inventory (Refresh: CTRL + R), color codes are entered correctly (Ex: 0xFFFFFF), etc.", "DesouXYZ | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                            MessageBox.Show("Unable to open selected gift.", "DesouXYZ | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

                rclrBtn2.Text = "Open Gift & Recolor Item";
                rtnGiftBox.Checked = false;
            }
        }

        private void BackgroundWorker2_DoWork(object sender, DoWorkEventArgs e)
        {
            Thread.Sleep(3000);

            // If the login button still says 'Loading...' Allow the user to set a sessionID with keystroke 'ALT + S'

            if(guna2Button3.Text == "Loading...")
                guna2Button3.Text = "Set Own Session (ALT + S)";

            /*while(true)
            {
                Thread.Sleep(120000);
                // await oService.CreateOsRefAsync(); (This no longer works out)
            }*/
        }
    }
}

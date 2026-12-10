using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DesouXYZ.AMF.Checksum;

namespace DesouXYZ.AMF.Services
{
    public class AMFGiftsService
    {

        private Request request;
        private string server;

        public dynamic GiftsCache;
        public dynamic OpenGiftsCache;
        public dynamic GiftLogCache;

        public AMFGiftsService(string serv)
        {
            request = new Request();
            server = serv;
        }

        public bool GiveGift(object actorid, object senderid, object relid, string ticket)
        {
            try
            {
                dynamic response = JsonConvert.DeserializeObject(request.Execute(server, "MovieStarPlanet.MobileServices.AMFGiftsService.GiveGift", new object[] { TicketGenerator.GenerateHeader(ticket), actorid, senderid, relid, 0, 1, GetRandomGiftWrap(), "0xFFFFFF,0x000000", "Test" }, true, true));
                if ((int)response == 0 || (int)response == 0.0 || response != null)
                    return true;
                else
                    return false;
            }
            catch (Exception) { return false; }
        }

        public async Task<bool> GiveGiftAsync(object actorid, object senderid, object relid, string ticket)
            => await Task.Run(async () =>
            {
                try
                {
                    MessageBox.Show(await request.ExecuteAsync(server, "MovieStarPlanet.MobileServices.AMFGiftsService.GiveGift", new object[] { TicketGenerator.GenerateHeader(ticket), actorid, senderid, relid, -1, GetRandomGiftWrap(), "0xFFFFFF,0x000000", "Test" }, true, true));
                    /*dynamic response = JsonConvert.DeserializeObject(await request.ExecuteAsync(server, "MovieStarPlanet.MobileServices.AMFGiftsService.GiveGiftOfCategory", new object[] { TicketGenerator.GenerateHeader(ticket), actorid, senderid, relid, 0, 1, GetRandomGiftWrap(), "0xFFFFFF,0x000000", "Test" }, true, true));
                    if ((int)response == 0 || (int)response == 0.0 || response != null)
                        return true;
                    else
                        return false;*/

                    return false;
                }
                catch (Exception) { return false; }
            });

        public void GetGiftsNewPaged(object actorid, string ticket)
        {
            try
            {
                dynamic response = JsonConvert.DeserializeObject(request.Execute(server, "MovieStarPlanet.WebService.Gifts.AMFGiftsService.GetGiftsNewPaged", new object[] { TicketGenerator.GenerateHeader(ticket), actorid, 0, 10000 }, true));
                GiftsCache = response;
            }
            catch(Exception) { }
        }

        public async Task GetGiftsNewPagedAsync(object actorid, string ticket)
            => await Task.Run(async () =>
            {
                try
                {
                    dynamic response = JsonConvert.DeserializeObject(await request.ExecuteAsync(server, "MovieStarPlanet.WebService.Gifts.AMFGiftsService.GetGiftsNewPaged", new object[] { TicketGenerator.GenerateHeader(ticket), actorid, 0, 10000 }, true));
                    GiftsCache = response;
                }
                catch (Exception) { }
            });

        public void OpenGift(object receiverid, object giftid, string ticket)
        {
            try
            {
                dynamic response = JsonConvert.DeserializeObject(request.Execute(server, "MovieStarPlanet.WebService.Gifts.AMFGiftsService.OpenGift", new object[] { TicketGenerator.GenerateHeader(ticket), receiverid, giftid }, true));
                OpenGiftsCache = response;
            }
            catch (Exception) { }
        }

        public async Task OpenGiftAsync(object receiverid, object giftid, string ticket)
            => await Task.Run(async () =>
            {
                try
                {
                    dynamic response = JsonConvert.DeserializeObject(await request.ExecuteAsync(server, "MovieStarPlanet.WebService.Gifts.AMFGiftsService.OpenGift", new object[] { TicketGenerator.GenerateHeader(ticket), receiverid, giftid }, true));
                    OpenGiftsCache = response;
                }
                catch (Exception) { }
            });

        public void GetGiftLog(object giftlog, string ticket)
        {
            try
            {
                dynamic response = JsonConvert.DeserializeObject(request.Execute(server, "MovieStarPlanet.WebService.Gifts.AMFGiftsService.GetGiftLog", new object[] { TicketGenerator.GenerateHeader(ticket), giftlog }, true));
                GiftLogCache = response;
            }
            catch (Exception) { }
        }

        public async Task GetGiftLogAsync(object giftlog, string ticket)
            => await Task.Run(async () =>
            {
                try
                {
                    dynamic response = JsonConvert.DeserializeObject(await request.ExecuteAsync(server, "MovieStarPlanet.WebService.Gifts.AMFGiftsService.GetGiftLog", new object[] { TicketGenerator.GenerateHeader(ticket), giftlog }, true));
                    GiftLogCache = response;
                }
                catch (Exception) { }
            });

        private string GetRandomGiftWrap()
        {
            double a = new Random().NextDouble() * 5 + 1;
            return "Gift_item_" + Math.Round(a).ToString() + ".swf";
        }

    }
}

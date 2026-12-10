using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesouXYZ.AMF.Services
{
    public class AMFMovieStarService
    {

        private Request request;
        private string server;

        public dynamic InventoryCache;
        public dynamic ItemCache;

        public AMFMovieStarService(string serv)
        {
            request = new Request();
            server = serv;
        }

        public void GetPagedActorClothesByCategories(object actorid)
        {
            try
            {
                dynamic response = JsonConvert.DeserializeObject(request.Execute(server, "MovieStarPlanet.WebService.MovieStar.AMFMovieStarService.GetPagedActorClothesByCategories", new object[] { actorid, new object[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 25, 26, 27, 28, 29, 30, 31, 32, 34, 35, 36, 37, 38, 39, 40, 41, 42, 43, 44, 45, 50, 55, 47, 60, 61, 70, 71, 86, 80, 84, 85, 88, 90, 91 }, 0, 10000 }, true));
                InventoryCache = response;
            }
            catch (Exception) { }
        }

        public async Task GetPagedActorClothesByCategoriesAsync(object actorid)
            => await Task.Run(async () =>
            {
                try
                {
                    dynamic response = JsonConvert.DeserializeObject(await request.ExecuteAsync(server, "MovieStarPlanet.WebService.MovieStar.AMFMovieStarService.GetPagedActorClothesByCategories", new object[] { actorid, new object[] { 1, 2, 5, 6, 7, 3, 8, 9, 10, 11, 12, 13, 14, 15, 25, 26, 27, 28, 29, 30, 31, 32, 34, 35, 36, 37, 38, 39, 40, 41, 42, 43, 44, 45, 50, 55, 47, 60, 61, 70, 71, 86, 80, 84, 85, 88, 90, 91 }, 0, 48 }, true));
                    InventoryCache = response;
                }
                catch (Exception) { }
            });

        public void GetActorClothesRel(object relid)
        {
            try
            {
                dynamic response = JsonConvert.DeserializeObject(request.Execute(server, "MovieStarPlanet.WebService.MovieStar.AMFMovieStarService.GetActorClothesRel", new object[] { relid }, true));
                ItemCache = response;
            }
            catch (Exception) { }
        }

        public async Task GetActorClothesRelAsync(object relid)
            => await Task.Run(async () =>
            {
                try
                {
                    dynamic response = JsonConvert.DeserializeObject(await request.ExecuteAsync(server, "MovieStarPlanet.WebService.MovieStar.AMFMovieStarService.GetActorClothesRel", new object[] { relid }, true));
                    ItemCache = response;
                }
                catch (Exception) { }
            });

    }
}

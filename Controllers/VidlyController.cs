using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Vidly.Models;
using Vidly.ViewModels;

namespace Vidly.Controllers
{
    public class VidlyController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Movies()
        {
            var movies = new List<Movie>
            {
                new Movie{Name = "Hilarious"},
                new Movie {Name = "Black Panther"}
            };

            var viewModel2 = new RandomMovieViewModel() { Movies = movies };

            return View(viewModel2);
        }
    }
} 
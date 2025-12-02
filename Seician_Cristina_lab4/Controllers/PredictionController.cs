using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.ML;
using Seician_Cristina_lab4.Data;
using Seician_Cristina_lab4.Models;
using static Plotly.NET.StyleParam;
using static Seician_Cristina_lab4.PricePredictionModel;
using static Seician_Cristina_lab4.TripDurationModel;

namespace Seician_Cristina_lab4.Controllers
{
    public class PredictionController : Controller
    {
        private readonly AppDbContext _context;

        public PredictionController(AppDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        public async Task<IActionResult> Price(PricePredictionModel.ModelInput input)
        {
            // Load the model
            MLContext mlContext = new MLContext();
            // Create predection engine related to the loaded train model
            ITransformer mlModel =
           mlContext.Model.Load(@"..\PricePredictionModel.mlnet", out var modelInputSchema);
            var predEngine = mlContext.Model.CreatePredictionEngine<PricePredictionModel.ModelInput,
           PricePredictionModel.ModelOutput>(mlModel);
            // Try model on sample data to predict fair price
            PricePredictionModel.ModelOutput result = predEngine.Predict(input);
            ViewBag.Price = result.Score;

            var history = new PredictionHistory
            {
                PassengerCount = input.Passenger_count,
                TripTimeInSecs = input.Trip_time_in_secs,
                TripDistance = input.Trip_distance,
                PaymentType = input.Payment_type,
                PredictedPrice = result.Score,
                CreatedAt = DateTime.Now
            };
            _context.PredictionHistories.Add(history);
            await _context.SaveChangesAsync();

            return View(input);
        }
        [HttpGet]
        public IActionResult Price()
        {
            return View();
        }


        //[HttpGet]
        //public async Task<IActionResult> History()
        //{
        //    var history = await _context.PredictionHistories
        //    .OrderByDescending(p => p.CreatedAt)
        //    .ToListAsync();
        //    return View(history);
        //}
        public IActionResult Duration(TripDurationModel.ModelInput input)
        {
            // Load the model
            MLContext mlContext = new MLContext();
            // Create predection engine related to the loaded train model
            ITransformer mlModel =
           mlContext.Model.Load(@"..\TripDurationModel.mlnet", out var modelInputSchema);
            var predEngine = mlContext.Model.CreatePredictionEngine<TripDurationModel.ModelInput,
           TripDurationModel.ModelOutput>(mlModel);
            // Try model on sample data to predict duration
            TripDurationModel.ModelOutput result = predEngine.Predict(input);
            ViewBag.Duration = result.Score;
            return View(input);
        }

        [HttpGet]
        public async Task<IActionResult> History(
        string? paymentType,
        float? minPrice,
        float? maxPrice,
        DateTime? startDate,
        DateTime? endDate,
        string? sortOrder)

        {
            var query = _context.PredictionHistories.AsQueryable();
            if (!string.IsNullOrEmpty(paymentType))
            {
                query = query.Where(p => p.PaymentType == paymentType);
            }
            if (minPrice.HasValue)
            {
                query = query.Where(p => p.PredictedPrice >= minPrice.Value);
            }
            if (maxPrice.HasValue)
            {
                query = query.Where(p => p.PredictedPrice <= maxPrice.Value);
            }
            if (startDate.HasValue)
                query = query.Where(p => p.CreatedAt.Date >= startDate.Value.Date);

            if (endDate.HasValue)
                query = query.Where(p => p.CreatedAt.Date <= endDate.Value.Date);

            query = sortOrder switch
            {
                "price_asc" => query.OrderBy(p => p.PredictedPrice),
                "price_desc" => query.OrderByDescending(p => p.PredictedPrice),
                "data_asc" => query.OrderBy(p => p.CreatedAt),
                "data_desc" => query.OrderByDescending(p => p.CreatedAt),
                _ => query.OrderBy(p => p.CreatedAt) 
            };

            ViewBag.CurrentPaymentType = paymentType;
            ViewBag.CurrentMinPrice = minPrice;
            ViewBag.CurrentMaxPrice = maxPrice;
            ViewBag.CurrentStartDate = startDate?.ToString("yyyy-MM-dd");
            ViewBag.CurrentEndDate = endDate?.ToString("yyyy-MM-dd");
            ViewBag.CurrentSortOrder = sortOrder;

            var result = await query.ToListAsync();
            return View(result);
        }
    }
}

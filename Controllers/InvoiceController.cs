using BuggyCode.Controllers;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.SQLite;

namespace BuggyApp.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class InvoiceController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetInvoice()
        {
            Utility util = new Utility();
            var client = util._connection;
            client.Open();
            SQLiteCommand cmd = client.CreateCommand();
            cmd.CommandText = @"SELECT * FROM InvoiceItems;";
            cmd.CommandType = CommandType.Text;

            SQLiteDataReader reader = cmd.ExecuteReader();
            List<Item> items = new List<Item>();
            while (reader.Read())
            {
                items.Add(new Item()
                {
                    name = reader.GetString("name"),
                    price = reader.GetDouble("price")
                });
            }
            client.Close();
            if (items.Count != 0) // NullReferenceException
            {
                return Ok(new { items });
            }
            return NotFound("No invoice found");
        }

        public class Item
        {
            public string name { get; set; }
            public double price { get; set; }
        }
    }
}

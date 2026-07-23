namespace ResturantA.Controllers
{

    using Microsoft.AspNetCore.Mvc;
    using ResturantA.Data;
    using ResturantA.Models;

    //namespace RestaurantAPI.Controllers
    //{
        // ── AUTH CONTROLLER ───────────────────────────────────────
        [ApiController]
        [Route("api/[controller]")]
        public class AuthController : ControllerBase
        {
            UserHelper helper = new UserHelper();

            [HttpPost("login")]
            public IActionResult Login([FromBody] User u)
            {
                var result = helper.Login(u.Username, u.Password);
                if (result.Status)
                    return Ok(result);
                else
                    return Unauthorized(result);
            }
        }

        // ── USER CONTROLLER ───────────────────────────────────────
        [ApiController]
        [Route("api/[controller]")]
        public class UsersController : ControllerBase
        {
            UserHelper helper = new UserHelper();

            [HttpGet]
            public IActionResult GetAll()
            {
                var result = helper.GetAllUsers(0);
                return Ok(result);
            }

            [HttpGet("{id}")]
            public IActionResult GetById(int id)
            {
                var result = helper.GetAllUsers(id);
                if (result.Status)
                    return Ok(result);
                else
                    return NotFound(result);
            }

            [HttpPost]
            public IActionResult Create([FromBody] User u)
            {
                var result = helper.CreateUser(u);
                if (result.Status)
                    return Ok(result);
                else
                    return BadRequest(result);
            }

            [HttpPut]
            public IActionResult Update([FromBody] User u)
            {
                var result = helper.UpdateUser(u);
                if (result.Status)
                    return Ok(result);
                else
                    return BadRequest(result);
            }

            [HttpDelete("{id}")]
            public IActionResult Delete(int id)
            {
                var result = helper.DeleteUser(id);
                if (result.Status)
                    return Ok(result);
                else
                    return NotFound(result);
            }
        }

        // ── CATEGORY CONTROLLER ───────────────────────────────────
        [ApiController]
        [Route("api/[controller]")]
        public class CategoriesController : ControllerBase
        {
            CategoryHelper helper = new CategoryHelper();

            [HttpGet]
            public IActionResult GetAll()
            {
                return Ok(helper.GetAllCategories(0));
            }

            [HttpGet("{id}")]
            public IActionResult GetById(int id)
            {
                var result = helper.GetAllCategories(id);
                return result.Status ? Ok(result) : NotFound(result);
            }

            [HttpPost]
            public IActionResult Create([FromBody] Category c)
            {
                var result = helper.CreateCategory(c);
                return result.Status ? Ok(result) : BadRequest(result);
            }

            [HttpPut]
            public IActionResult Update([FromBody] Category c)
            {
                var result = helper.UpdateCategory(c);
                return result.Status ? Ok(result) : BadRequest(result);
            }

            [HttpDelete("{id}")]
            public IActionResult Delete(int id)
            {
                var result = helper.DeleteCategory(id);
                return result.Status ? Ok(result) : NotFound(result);
            }
        }

        // ── MENU ITEM CONTROLLER ──────────────────────────────────
        [ApiController]
        [Route("api/[controller]")]
        public class MenuItemsController : ControllerBase
        {
            MenuItemHelper helper = new MenuItemHelper();

            [HttpGet]
            public IActionResult GetAll()
            {
                return Ok(helper.GetAllMenuItems(0));
            }

            [HttpGet("{id}")]
            public IActionResult GetById(int id)
            {
                var result = helper.GetAllMenuItems(id);
                return result.Status ? Ok(result) : NotFound(result);
            }

            [HttpPost]
            public IActionResult Create([FromBody] MenuItem m)
            {
                var result = helper.CreateMenuItem(m);
                return result.Status ? Ok(result) : BadRequest(result);
            }

            [HttpPut]
            public IActionResult Update([FromBody] MenuItem m)
            {
                var result = helper.UpdateMenuItem(m);
                return result.Status ? Ok(result) : BadRequest(result);
            }

            [HttpDelete("{id}")]
            public IActionResult Delete(int id)
            {
                var result = helper.DeleteMenuItem(id);
                return result.Status ? Ok(result) : NotFound(result);
            }
        }

        // ── TABLE CONTROLLER ──────────────────────────────────────
        [ApiController]
        [Route("api/[controller]")]
        public class TablesController : ControllerBase
        {
            TableHelper helper = new TableHelper();

            [HttpGet]
            public IActionResult GetAll()
            {
                return Ok(helper.GetAllTables(0));
            }

            [HttpGet("{id}")]
            public IActionResult GetById(int id)
            {
                var result = helper.GetAllTables(id);
                return result.Status ? Ok(result) : NotFound(result);
            }

            [HttpPost]
            public IActionResult Create([FromBody] RestaurantTable t)
            {
                var result = helper.CreateTable(t);
                return result.Status ? Ok(result) : BadRequest(result);
            }

            [HttpPut]
            public IActionResult Update([FromBody] RestaurantTable t)
            {
                var result = helper.UpdateTable(t);
                return result.Status ? Ok(result) : BadRequest(result);
            }

            [HttpDelete("{id}")]
            public IActionResult Delete(int id)
            {
                var result = helper.DeleteTable(id);
                return result.Status ? Ok(result) : NotFound(result);
            }
        }

        // ── ORDER CONTROLLER ──────────────────────────────────────
        [ApiController]
        [Route("api/[controller]")]
        public class OrdersController : ControllerBase
        {
            OrderHelper helper = new OrderHelper();

            [HttpGet]
            public IActionResult GetAll()
            {
                return Ok(helper.GetAllOrders(0));
            }

            [HttpGet("{id}")]
            public IActionResult GetById(int id)
            {
                var result = helper.GetAllOrders(id);
                return result.Status ? Ok(result) : NotFound(result);
            }

            [HttpPost]
            public IActionResult Create([FromBody] Order o)
            {
                var result = helper.CreateOrder(o);
                return result.Status ? Ok(result) : BadRequest(result);
            }

            [HttpPut("{id}/status")]
            public IActionResult UpdateStatus(int id, [FromQuery] string status)
            {
                var result = helper.UpdateOrderStatus(id, status);
                return result.Status ? Ok(result) : BadRequest(result);
            }

            [HttpPut("{id}/cancel")]
            public IActionResult Cancel(int id)
            {
                var result = helper.CancelOrder(id);
                return result.Status ? Ok(result) : BadRequest(result);
            }
        }

        // ── BILL CONTROLLER ───────────────────────────────────────
        [ApiController]
        [Route("api/[controller]")]
        public class BillsController : ControllerBase
        {
            BillHelper helper = new BillHelper();

            [HttpGet]
            public IActionResult GetAll()
            {
                return Ok(helper.GetAllBills(0));
            }

            [HttpGet("{id}")]
            public IActionResult GetById(int id)
            {
                var result = helper.GetAllBills(id);
                return result.Status ? Ok(result) : NotFound(result);
            }

            [HttpPost("generate")]
            public IActionResult Generate([FromBody] Bill b)
            {
                var result = helper.GenerateBill(b);
                return result.Status ? Ok(result) : BadRequest(result);
            }
        }
    }








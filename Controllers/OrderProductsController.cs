using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MyMvcApp.Data;
using MyMvcApp.Models;

namespace MyMvcApp.Controllers
{
    public class OrdersProductsController : Controller
    {
        private readonly DeliveryDbContext _context;

        public OrdersProductsController(DeliveryDbContext context)
        {
            _context = context;
        }

        // GET: OrdersProducts
        public async Task<IActionResult> Index()
        {
            var deliveryDbContext = _context.OrdersProducts.Include(o => o.Order).Include(o => o.Product);
            return View(await deliveryDbContext.ToListAsync());
        }

        // GET: OrdersProducts/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ordersProduct = await _context.OrdersProducts
                .Include(o => o.Order)
                .Include(o => o.Product)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (ordersProduct == null)
            {
                return NotFound();
            }

            return View(ordersProduct);
        }

        // GET: OrdersProducts/Create
        public IActionResult Create()
        {
            var orders = _context.Orders
                .AsNoTracking()
                .OrderByDescending(o => o.Id)
                .Select(o => new { o.Id, Title = $"Заказ #{o.Id} от {o.OrderDate:dd.MM.yyyy}" })
                .ToList();

            var products = _context.Products
                .AsNoTracking()
                .OrderBy(p => p.Name)
                .ToList();

            // здесь НЕ используем ordersProduct.*, потому что его нет в этом методе
            ViewData["OrderId"] = new SelectList(orders,   "Id", "Title");
            ViewData["ProductId"] = new SelectList(products, "Id", "Name");

            ViewData["Title"] = "Добавить товар в заказ";
            return View();
        }

        // POST: OrdersProducts/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,OrderId,ProductId")] OrdersProduct ordersProduct)
        {
            if (ModelState.IsValid)
            {
                _context.Add(ordersProduct);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
           var orders = _context.Orders.AsNoTracking()
                .OrderByDescending(o => o.Id)
                .Select(o => new { o.Id, Title = $"Заказ #{o.Id} от {o.OrderDate:dd.MM.yyyy}" })
                .ToList();

            var products = _context.Products.AsNoTracking()
                .OrderBy(p => p.Name)
                .ToList();
            ViewData["OrderId"]   = new SelectList(orders,   "Id", "Title", ordersProduct.OrderId);
            ViewData["ProductId"] = new SelectList(products, "Id", "Name",  ordersProduct.ProductId);
            return View(ordersProduct);
        }

        // GET: OrdersProducts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ordersProduct = await _context.OrdersProducts.FindAsync(id);
            if (ordersProduct == null)
            {
                return NotFound();
            }
            ViewData["OrderId"] = new SelectList(_context.Orders, "Id", "Id", ordersProduct.OrderId);
            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Id", ordersProduct.ProductId);
            return View(ordersProduct);
        }

        // POST: OrdersProducts/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,OrderId,ProductId")] OrdersProduct ordersProduct)
        {
            if (id != ordersProduct.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ordersProduct);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OrdersProductExists(ordersProduct.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["OrderId"] = new SelectList(_context.Orders, "Id", "Id", ordersProduct.OrderId);
            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Id", ordersProduct.ProductId);
            return View(ordersProduct);
        }

        // GET: OrdersProducts/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ordersProduct = await _context.OrdersProducts
                .Include(o => o.Order)
                .Include(o => o.Product)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (ordersProduct == null)
            {
                return NotFound();
            }

            return View(ordersProduct);
        }

        // POST: OrdersProducts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ordersProduct = await _context.OrdersProducts.FindAsync(id);
            if (ordersProduct != null)
            {
                _context.OrdersProducts.Remove(ordersProduct);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool OrdersProductExists(int id)
        {
            return _context.OrdersProducts.Any(e => e.Id == id);
        }
    }
}

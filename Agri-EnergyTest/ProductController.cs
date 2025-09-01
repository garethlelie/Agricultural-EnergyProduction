using Agri_EnergyMVC.Controllers;
using Agri_EnergyMVC.Models;
using Agri_EnergyMVC.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Agri_EnergyTest
{
    [TestClass]
    public class ProductControllerTests
    {
        private Mock<ProductService> _mockProductService;
        private Mock<FarmerService> _mockFarmerService;
        private Mock<ILogger<ProductController>> _mockLogger;
        private ProductController _controller;

        [TestInitialize]
        public void Setup()
        {
            _mockProductService = new Mock<ProductService>();
            _mockFarmerService = new Mock<FarmerService>();
            _mockLogger = new Mock<ILogger<ProductController>>();

            _controller = new ProductController(
                _mockProductService.Object,
                _mockFarmerService.Object,
                _mockLogger.Object
            );
        }

        [TestMethod]
        public async Task Index_ReturnsView_WithProductList()
        {
            // Arrange
            var products = new List<Product>
            {
                new Product { ProductID = 1, ProductName = "Tomato", ProductCategory = "Vegetable", ProductDate = System.DateTime.Now, FarmerID = 1 },
                new Product { ProductID = 2, ProductName = "Apple", ProductCategory = "Fruit", ProductDate = System.DateTime.Now, FarmerID = 2 }
            };
            _mockProductService.Setup(p => p.GetAllProductsAsync()).ReturnsAsync(products);

            // Act
            var result = await _controller.Index();

            // Assert
            var viewResult = result as ViewResult;
            Assert.IsNotNull(viewResult);
            var model = viewResult.Model as List<Product>;
            Assert.IsNotNull(model);
            Assert.AreEqual(2, model.Count);
        }

        [TestMethod]
        public async Task CreateProduct_WithInvalidModel_ReturnsView()
        {
            // Arrange
            var invalidProduct = new Product { ProductID = 1, ProductName = "", ProductCategory = "", ProductDate = System.DateTime.Now, FarmerID = 1 };
            _controller.ModelState.AddModelError("ProductName", "Required");

            // Act
            var result = await _controller.CreateProduct(invalidProduct);

            // Assert
            var viewResult = result as ViewResult;
            Assert.IsNotNull(viewResult);
            Assert.AreEqual(invalidProduct, viewResult.Model);
        }
    }
}

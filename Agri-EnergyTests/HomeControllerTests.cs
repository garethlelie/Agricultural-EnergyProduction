using Agri_EnergyMVC.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Moq.Protected;

namespace Agri_EnergyTest
{
    [TestClass] // Marks this class as a test class
    public class HomeControllerTests
    {
        //(Farber, 2022)
        private Mock<ILogger<HomeController>> _mockLogger; // Mocked logger instance

        [TestInitialize]
        public void Setup()
        {
            // Initialize the logger mock before each test runs
            //(Farber, 2022)
            _mockLogger = new Mock<ILogger<HomeController>>();
        }

        // Creates a mock HttpClient that returns a predefined HttpResponseMessage
        private HttpClient CreateMockHttpClient(HttpResponseMessage response)
        {
            var handlerMock = new Mock<HttpMessageHandler>();

            handlerMock
                .Protected() // Access protected SendAsync method
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync", // Method to mock
                    //(Farber, 2022)
                    ItExpr.IsAny<HttpRequestMessage>(), // Any request
                    ItExpr.IsAny<CancellationToken>()) // Any cancellation token
                .ReturnsAsync(response); // Return the given response

            return new HttpClient(handlerMock.Object); // Return HttpClient using the mocked handler
        }

        // Creates a controller instance with a mock authenticated user in a given role
        private HomeController CreateControllerWithUser(string role, HttpClient client)
        {
            // Create mock user with the specified role
            var user = new ClaimsPrincipal(new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.Name, "test@example.com"),
                new Claim(ClaimTypes.Role, role)
            }, "mock"));

            // Attach the user to the controller's HttpContext
            var controller = new HomeController(_mockLogger.Object, client)
            {
                ControllerContext = new ControllerContext
                {
                    HttpContext = new DefaultHttpContext { User = user }
                }
            };
            return controller;
        }

        [TestMethod]
        public async Task Index_ApiReturnsSuccess_SetsViewBagInformation()
        {
            // Arrange: setup a mock HTTP response with status OK and API content
            var httpClient = CreateMockHttpClient(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent("API DATA")
            });

            // Create controller with a fake unauthenticated user to avoid null reference on User.Identity
            var controller = new HomeController(_mockLogger.Object, httpClient)
            {
                ControllerContext = new ControllerContext
                {
                    HttpContext = new DefaultHttpContext
                    {
                        User = new ClaimsPrincipal(new ClaimsIdentity()) // Unauthenticated but valid
                    }
                }
            };

            // Act: invoke the Index method
            var result = await controller.Index();

            // Assert: the result should be a View with ViewBag.information set to "API DATA"
            var viewResult = result as ViewResult;
            Assert.IsNotNull(viewResult);
            Assert.AreEqual("API DATA", controller.ViewBag.information);
        }

        [TestMethod]
        public async Task Index_ApiThrowsException_SetsDefaultInformation()
        {
            // Arrange: simulate an exception thrown by the API call
            var handlerMock = new Mock<HttpMessageHandler>();
            handlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>("SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ThrowsAsync(new HttpRequestException("API error"));

            var httpClient = new HttpClient(handlerMock.Object);

            // Create controller with unauthenticated user to test fallback message
            var controller = new HomeController(_mockLogger.Object, httpClient)
            {
                ControllerContext = new ControllerContext
                {
                    HttpContext = new DefaultHttpContext
                    {
                        User = new ClaimsPrincipal(new ClaimsIdentity()) // Avoid null
                    }
                }
            };

            // Act: invoke Index
            var result = await controller.Index();

            // Assert: fallback message should be assigned to ViewBag.information
            var viewResult = result as ViewResult;
            Assert.IsNotNull(viewResult);
            Assert.AreEqual("building an innovative agricultural energy connection platform", controller.ViewBag.information);
        }

        [TestMethod]
        public async Task Index_AuthenticatedFarmer_RedirectsToFarmerDashboard()
        {
            // Arrange: simulate an authenticated "Farmer"
            var httpClient = CreateMockHttpClient(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent("info")
            });

            var controller = CreateControllerWithUser("Farmer", httpClient);

            // Act: invoke Index
            var result = await controller.Index();

            // Assert: redirection to Farmer dashboard should occur
            var redirect = result as RedirectToActionResult;
            Assert.IsNotNull(redirect);
            Assert.AreEqual("Dashboard", redirect.ActionName);
            Assert.AreEqual("Farmer", redirect.ControllerName);
        }

        [TestMethod]
        public async Task Index_AuthenticatedEmployee_RedirectsToEmployeeDashboard()
        {
            // Arrange: simulate an authenticated "Employee"
            var httpClient = CreateMockHttpClient(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent("info")
            });

            var controller = CreateControllerWithUser("Employee", httpClient);

            // Act: invoke Index
            var result = await controller.Index();

            // Assert: redirection to Employee dashboard should occur
            var redirect = result as RedirectToActionResult;
            Assert.IsNotNull(redirect);
            Assert.AreEqual("Dashboard", redirect.ActionName);
            Assert.AreEqual("Employee", redirect.ControllerName);
        }

        [TestMethod]
        public async Task Index_UnauthenticatedUser_ReturnsView()
        {
            // Arrange: simulate an unauthenticated user
            var httpClient = CreateMockHttpClient(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent("info")
            });

            var controller = new HomeController(_mockLogger.Object, httpClient)
            {
                ControllerContext = new ControllerContext
                {
                    HttpContext = new DefaultHttpContext() // No user or identity provided
                }
            };

            // Act: invoke Index
            var result = await controller.Index();

            // Assert: user should receive the normal view (not redirected)
            var viewResult = result as ViewResult;
            Assert.IsNotNull(viewResult);
        }
    }
}

//References:
//Farber, A. (2022, November 30). C# - mocking httpclient in unit tests - stack overflow. https://stackoverflow.com/questions/36425008/mocking-httpclient-in-unit-tests (Accessed 5/14/2025)
// Damir’s Corner. (2023, December 22). Mocking httpclient in unit tests. Mocking HttpClient in unit tests. https://www.damirscorner.com/blog/posts/20231222-MockingHttpClientInUnitTests.html (Accessed 5/14/2025)
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.Extensions.Primitives;
//using Moq;
//using school_test.Controllers;
//using school_test.Data.DTO.AuthenticationDTO;
//using school_test.Services.IAuthService;
//using school_test.Tests.Moq;
//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace school_test.Tests
//{
//    //public class AuthenticationControllerTests
//    {
//        [Fact]
//        public async Task ReturnsJSONWhenUserExists()
//        {
//            List<IdentityUser> identityUsers = new List<IdentityUser>
//            {
//                new IdentityUser
//                {
//                    UserName = "testLogin",
//                    Email = "testEmail"
//                }
//            };
//            AuthenticationController controller = Arrange(identityUsers);
//            AuthenticationDTO authenticationDTO = new AuthenticationDTO
//            {
//                Email = "testLogin",
//                Password = "123456"
//            };

//            IActionResult result = await controller.Post(authenticationDTO);

//            OkObjectResult createdResult = Assert.IsType<OkObjectResult>(result);
//            Assert.NotNull(createdResult.Value);
//            UserInfoDTO userInfo = Assert.IsType<UserInfoDTO>(createdResult.Value);
//            Assert.Equal("testLogin", userInfo.Username);
//            Assert.Equal("testEmail", userInfo.Email);
//            Assert.Equal("some.access.token", userInfo.Token);
//            StringValues cookies = controller.Response.Headers.SetCookie;
//            Assert.Contains(cookies, c => c.Contains("Refresh-Token"));
            
//        }

//        [Fact]
//        public async Task ReturnsProblemDetailsWhenUserFailByName()
//        {
//            AuthenticationController controller = Arrange(new List<IdentityUser>());
//            AuthenticationDTO authenticationDTO = new AuthenticationDTO
//            {
//                Email = "testLogin",
//                Password = "123456"
//            };

//            IActionResult result = await controller.Post(authenticationDTO);

//            ObjectResult createdResult = Assert.IsType<ObjectResult>(result);
//            ProblemDetails problemDetails = createdResult.Value as ProblemDetails;
//            Assert.Equal("User credentials are invalid", problemDetails.Detail);
//            Assert.Equal(StatusCodes.Status400BadRequest, problemDetails.Status);
//            Assert.Equal("Authentication failed", problemDetails.Title);
//        }

//        [Fact]
//        public async Task ReturnsProblemDetailsWhenUserFailByPassword()
//        {
//            //AuthenticationController controller = Arrange(new List<IdentityUser>());
//            AuthenticationDTO authenticationDTO = new AuthenticationDTO
//            {
//                Email = "testLogin",
//                Password = "wrongPassword"
//            };

//            //IActionResult result = await controller.Post(authenticationDTO);

//            //ObjectResult createdResult = Assert.IsType<ObjectResult>(result);
//            //ProblemDetails problemDetails = createdResult.Value as ProblemDetails;
//            //Assert.Equal("User credentials are invalid", problemDetails.Detail);
//            //Assert.Equal(StatusCodes.Status400BadRequest, problemDetails.Status);
//            //Assert.Equal("Authentication failed", problemDetails.Title);
//        }

//        // Created to simplify Arrange stage
//        //private AuthenticationController Arrange(List<IdentityUser> identityUsers)
//        //{
//        //    UserManager<IdentityUser> moqUserManager = UserManagerMoq.MockUserManager(identityUsers).Object;
//        //    IdentityUser user = new IdentityUser { UserName = "testUser" };
//        //    ITokenService moqRefreshTokenService = RefreshTokenServiceMoq.MockRefreshtokenService();
//        //    //AuthenticationController controller = new(moqUserManager, moqRefreshTokenService);
//        //    //controller.ControllerContext = new ControllerContext
//        //    //{
//        //    //    HttpContext = new DefaultHttpContext()
//        //    //};

//        //    //return controller;
//        //}
//    }
//}

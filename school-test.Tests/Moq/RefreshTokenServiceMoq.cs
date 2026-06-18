using Microsoft.AspNetCore.Identity;
using Moq;
using school_test.Data.Tokens;
using school_test.Services.IAuthService;
using System;
using System.Collections.Generic;
using System.Text;

namespace school_test.Tests.Moq
{
    internal class RefreshTokenServiceMoq
    {
        public static ITokenService MockRefreshtokenService()
        {
            Mock<ITokenService> moq = new Mock<ITokenService>();
            RefreshToken refreshToken = new(Guid.NewGuid().ToString());
            string accessToken = "some.access.token";
            moq.Setup(m => m.CreateNewRefreshToken(It.IsAny<IdentityUser>())).ReturnsAsync(refreshToken);
            moq.Setup(m => m.CreateNewJwtSecurityToken(It.IsAny<IdentityUser>())).ReturnsAsync(accessToken);

            return moq.Object;
        }
    }
}

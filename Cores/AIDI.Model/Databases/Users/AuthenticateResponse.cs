using AIDI.Model.Systems.DataAuthenticateResponses;
using Newtonsoft.Json;
using System;

namespace AIDI.Model.Databases.Users
{
    // [Serialization]
    public class AuthenticateResponseModel
    {
        public string Id { get; set; }

        public string UserName { get; set; }

        public string FullName { get; set; }

        public string Token { get; set; }

        public byte Status { get; set; }

        public bool? IsAdmin { get; set; }

        public string Claims { get; set; }

        // [JsonIgnore]
        public string RefreshTokens { get; set; }

        public string CustomerId { get; set; }

        public AuthenticateResponseModel()
        {

        }

        public AuthenticateResponseModel(DataAuthenticateResponseModel dataAuthenticateResponseModel)
        {
            Id = dataAuthenticateResponseModel.Id;
            UserName = dataAuthenticateResponseModel.UserName;
            FullName = dataAuthenticateResponseModel.FullName;
            Token = dataAuthenticateResponseModel.Token;
            Status = dataAuthenticateResponseModel.Status;
            IsAdmin = dataAuthenticateResponseModel.IsAdmin;
        }

        public AuthenticateResponseModel(DataAuthenticateResponseModel dataAuthenticateResponseModel, string token, string claims)
        {
            Id = dataAuthenticateResponseModel.Id;
            UserName = dataAuthenticateResponseModel.UserName;
            FullName = dataAuthenticateResponseModel.FullName;
            Status = dataAuthenticateResponseModel.Status;
            Token = token;
            IsAdmin = dataAuthenticateResponseModel.IsAdmin;
            Claims = claims;
        }

        public AuthenticateResponseModel(DataAuthenticateResponseModel dataAuthenticateResponseModel, string token, string refeshToken, string claims)
        {
            Id = dataAuthenticateResponseModel.Id;
            UserName = dataAuthenticateResponseModel.UserName;
            FullName = dataAuthenticateResponseModel.FullName;
            Status = dataAuthenticateResponseModel.Status;
            Token = token;
            IsAdmin = dataAuthenticateResponseModel.IsAdmin;

            Claims = claims;

            RefreshTokens = refeshToken;

            CustomerId = dataAuthenticateResponseModel.CustomerId;
        }
    }
}

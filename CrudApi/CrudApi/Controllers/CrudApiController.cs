namespace CrudApi.Controllers
{
    using Azure;
    #region Using Directives

    #region Using Directives

    using CrudApi.Data;
    using CrudApi.Data.Migrations;
    using CrudApi.Models;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Options;
    using NKit.Settings.Default;
    using NKit.Utilities.Email;
    using NKit.Web;
    using NKit.Web.Client;
    using NKit.Web.Service.RestApi;

    #endregion //Using Directives

    #endregion //Using Directives

    [Route("api/[controller]")]
    [ApiController]
    public class CrudApiController : NKitWebApiControllerCrud<DbRepo>
    {
        #region Constructors

        public CrudApiController(
            DbRepo dbContext, 
            IHttpContextAccessor httpContextAccessor, 
            IOptions<NKitGeneralSettings> generalOptions, 
            IOptions<NKitWebApiControllerSettings> webApiControllerOptions, 
            IOptions<NKitDbContextSettings> databaseOptions, 
            IOptions<NKitEmailClientServiceSettings> emailOptions, 
            IOptions<NKitLoggingSettings> loggingOptions, 
            IOptions<NKitWebApiClientSettings> webApiClientOptions, 
            NKitEmailClientService emailClientService, 
            ILogger<CrudApiController> logger, 
            IWebHostEnvironment environment) : base(dbContext, httpContextAccessor, generalOptions, webApiControllerOptions, databaseOptions, emailOptions, loggingOptions, webApiClientOptions, emailClientService, logger, environment)
        {
        }

        #endregion //Constructors

        #region Controller Custom Actions

        [HttpGet, Route("Order/OrderNumber={orderNumber}")]
        [Produces(MimeContentType.TEXT_PLAIN, MimeContentType.APPLICATION_JSON, MimeContentType.APPLICATION_XML)]
        public ActionResult GetOrderByOrderNumber(string orderNumber)
        {
            try
            {
                string requestName = $"{nameof(GetOrderByOrderNumber)}";
                string responseMessage = string.Empty;
                ValidateRequestMethod(HttpVerb.GET);

                Order order = DbContext.GetOrderByOrderNumber(orderNumber);
                LogWebResponse(requestName, order, out responseMessage);
                return Ok(responseMessage);
            }
            catch (Exception ex)
            {
                base.HandleException(ex);
                throw ex;
            }
            finally
            {
                DisposeEntityContext();
            }
        }

        #endregion //Controller Custom Actions
    }
}

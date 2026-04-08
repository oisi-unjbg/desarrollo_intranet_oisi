namespace AKDEMIC.ECONOMICMANAGEMENT.Services.VisaNet.Models
{
    #region Generic Response VISA
    public class VisaGenericHeaderModel
    {
        public string ecoreTransactionUUID { get; set; }
        public string ecoreTransactionDate { get; set; }
        public string millis { get; set; }
    }

    public class VisaGenericDataModel
    {
        public string CURRENCY { get; set; }
        public string TRANSACTION_DATE { get; set; }
        public string TERMINAL { get; set; }
        public string ACTION_CODE { get; set; }
        public string TRACE_NUMBER { get; set; }
        public string ECI_DESCRIPTION { get; set; }
        public string ECI { get; set; }
        public string CARD { get; set; }
        public string BRAND { get; set; }
        public string MERCHANT { get; set; }
        public string STATUS { get; set; }
        public string ADQUIRENTE { get; set; }
        public string ACTION_DESCRIPTION { get; set; }
        public string ID_UNICO { get; set; }
        public string AMOUNT { get; set; }
        public string PROCESS_CODE { get; set; }
        public string TRANSACTION_ID { get; set; }
    }
    #endregion

    #region SuccessModelResponse

    public class VisaSuccessfullResponseModel
    {
        public VisaGenericHeaderModel Header { get; set; }
        public VisaSuccessOrderModel Order { get; set; }
        public VisaSuccessDataModel DataMap { get; set; }
    }

    public class VisaSuccessOrderModel
    {
        public string tokenId { get; set; }
        public string purchaseNumber { get; set; }
        public string productId { get; set; }
        public string amount { get; set; }
        public string currency { get; set; }
        public string authorizedAmount { get; set; }
        public string authorizationCode { get; set; }
        public string actionCode { get; set; }
        public string traceNumber { get; set; }
        public string transactionDate { get; set; }
        public string transactionId { get; set; }
    }

    public class VisaSuccessDataModel : VisaGenericDataModel
    {
        public string RECURRENCE_STATUS { get; set; }
        public string AUTHORIZATION_CODE { get; set; }
    }

    #endregion


    public class VisaApiReesponse
    {
        public bool Succesful { get; set; }
        public string Response { get; set; }
    }

    #region ErrorModelResponse
    public class VisaErrorReponseModel
    {
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
        public VisaGenericHeaderModel Header { get; set; }
        public VisaGenericDataModel Data { get; set; }
    }
    #endregion


}

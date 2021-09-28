//<-- *************************************************************************************************************************************  -- >
//<-- Module Name : ../js/Common/CommonValidation.js                                                                                         -- >
//<-- Created By : Jaryd Naicker                                                                                                             -- >
//<-- Date : 2021/05/27                                                                                                                      -- >
//<-- Comment : This Javascript file contains all common validation methods used within the front end screens                                -- >
//<-- Log Number       Version      Customer      Date                      Name                 Change                                      -- >
//<--                  1.000                      20210527                  Jaryd Naicker        Initial Version                             -- >
//<-- *************************************************************************************************************************************  -- >



function CheckIfNumber(Value) {
    
    return !isNaN(parseFloat(Value)) && isFinite(Value);
}
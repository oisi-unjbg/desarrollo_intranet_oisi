var ResetPassword = function () {
    
    var validate = function () { 
        $("#form").validate({
            rules: {
                ConfirmPassword: {
                    equalTo: "#Password"
                }
            }
        });
    }; 

    return {
        init: function () {
            validate();
        }
    };
}();


$(function () {
   ResetPassword.init();
});

var InitApp = function () {
    var form = {     
        init: function () {
            $("#form-answers").validate({
                submitHandler: function (form) {
                    var btn = $(form).find("button[ type='submit']");
                    btn.addLoader();
                    var objectList = new FormData();
                    objectList.append(`RecordId`, $("#recordId").val());            
                    objectList.append(`StudentId`, $("#studentId").val());            
                    $('.inpt-response').each(function (i, obj) {
                        var id = $(this).data('id');
                        objectList.append(`ListRendered[${i}].Id`, id);         
                        objectList.append(`ListRendered[${i}].Score`, $(this).val());            
                    });
                 
                    $.ajax({
                        type: "POST",
                        url: `/admin/ficha-evaluacion/evaluar-preguntas-texto`.proto().parseURL(),
                        processData: false,
                        contentType: false,
                        data: objectList,          
                        success: function () {      
                            btn.removeLoader();
                            btn.attr('disabled', true); 
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        },
                        error: function (error) {
                            btn.removeLoader();
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                        }

                    });
                }

            });
        }
    };
    return {
        init: function () {
            form.init();
            
        }
    };
}();

$(function () {
    InitApp.init();
});
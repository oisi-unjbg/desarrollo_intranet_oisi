var UploadGraduates = function () {
    var table = null;
    var datatable = {
        init: function (_data) {
            table = $('#tbl-data').DataTable({
                serverSide: false,
                data: _data,
                columns: [
                    { data: 'indexRow', title: 'N° Fila' },
                    { data: 'fullName', title: 'Estudiante' },
                    { data: 'userName', title: 'Código' },
                    { data: 'careerName', title: 'Escuela Profesional' },
                    { data: 'error', title: 'Detalle del error' }                   
                ]
            });
        }
    };
   
    var validate = {
        process: function () {
            $("#file-form").validate({
                submitHandler: function (e) {
                    if (table != null) {
                        table.destroy();
                    }
                    var formData = new FormData($(e).get(0));
                    var btn = $("#file-form button[type='submit']");
                    btn.addLoader();

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false,
                        beforeSend: function () {
                            $("#text-count").html('');
                            $("#message-alert").hide();
                            $("#div_datatable").hide();
                        }
                    })
                        .done(function (data) {            
                            $("#message-alert").show();                           
                            $("#text-count").html(`Se actualizaron ${data.uploadRows} registros`);
                            $("#div_datatable").show();
                            datatable.init(data.errorList);
                  
                            //toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);              
                            
                        })
                        .fail(function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                        })
                        .always(function () {
                            btn.removeLoader();
                        });
                }
            });
        }   

    };

    var select = {
        init: function () {
            this.format.init();
        },
        format: {
            init: function () {
                this.load();
            },
            load: function () {
                $("#formatType").select2();
            }
        }
    }

    return {
        init: function () {
            validate.process();
            select.init();
        }
    };
}();

$(function () {
    UploadGraduates.init();
});
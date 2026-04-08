var PurchaseOrder = function () {
    var private = {
        objects: {}
    };
    var model = function () {
        $("#btn-add").on('click', function () {          

            var validator = $("#add-form").validate();
            validator.resetForm();
            $("#add_modal").modal('show');
      
        });
    }

    var inputs = {
        init: function () {
            $("#search").doneTyping(function () {
                private.objects["tbl-data"].draw();
            });
            $(document).on('change', '.custom-file-input', function (event) {             
                $(this).valid();
                $(this).next('.custom-file-label').html(event.target.files[0].name);                
            });                    
            var currentDate = new Date();
            $("#cEndDate").datepicker("setStartDate", currentDate);    
            $("#cEndDate").on('changeDate', function (e) {
                $(this).valid();
            });
            
        }
    };
                       
                       
                       
                       
    var options = {
        columnDefs: [
            { "orderable": false, "targets": [1] }
        ],
        ajax: {
            type: "GET",
            dataType: "JSON",
            url: `/oficina-de-adquisiciones/obtener-ordenes-de-compra`.proto().parseURL(),
            data: function (values) {
                values.searchValue = $("#search").val();
            }
        },
        columns: [

            { data: "title" },
            { data: "description" },
            { data: "startDate" },
            { data: "endDate" }       
            
        ]
    };

    var validate = {
        add: function () {
            $("#add-form").validate({               
                submitHandler: function (form) {
                    var formData = new FormData($(form).get(0));
                    var btn = $("#cbtnCreate");
                    btn.addLoader();
                    event.preventDefault();
                    $.ajax({
                        type: 'POST',
                        url: `/oficina-de-adquisiciones/crear-orden-de-compra`.proto().parseURL(),
                        data: formData,
                        contentType: false,
                        processData: false,
                        success: function (file) {
                            $(form)[0].reset();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        },
                        error: function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                        },
                        complete: function () {
                            btn.removeLoader();
                        }
                    });
                }
            });

        }

    };
  
    var dataTable = {
        init: function () {
            private.objects["tbl-data"] = $("#datatable").DataTable(options);            
        }
    };

    return {
        init: function () {
            model();
            dataTable.init();
            inputs.init();
            validate.add();
            
        }
    };
}();

$(function () {
    PurchaseOrder.init();
});
var InitApp = function () {
    var private = {
        objects: {}
    };
    var inputs = {
        init: function () {
            $("#search").doneTyping(function () {
                private.objects["tbl-data"].draw();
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
            url: `/alumno/informes/obtener-empresas-trabajadas`.proto().parseURL(),
            data: function (values) {
                values.searchValue = $("#search").val();
            }
        },
        columns: [

            { data: "companyName", title: "Empresa" },
            { data: "startDate", title: "Fecha de inicio" },
            { data: "endDate", title: "Fecha de fin" },
            {
                data: null,
                title: "Opciones",
                render: function (data, type, row, meta) {
                    return `<button type="button" data-id="${data.id}" class="btn btn-sm btn-primary init"> Iniciar Solicitud </button> <button type="button" data-id="${data.id}" class="btn btn-sm btn-info detail"> Ver Detalles </button>`;
                }
            }
        ]
    };
    var validate = function () {
        $(document).on('change', '.custom-file-input', function (event) {
            $("#Document").valid();
            $(this).next('.custom-file-label').html(event.target.files[0].name);
        });
        $("#frm-internship-request").validate({
            submitHandler: function (form, e) {
                var formData = new FormData($(form).get(0));
                var btn = $(form).find("button[type='submit']");
                btn.addLoader();
                event.preventDefault();
                $.ajax({
                    type: 'POST',
                    url: `/alumno/informes/crear-solicitud-de-convalidacion`.proto().parseURL(),
                    data: formData,
                    contentType: false,
                    processData: false,
                    success: function () {
                        private.objects["tbl-data"].draw();
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                    },
                    error: function (error) {
                        toastr.error(error.responseText, _app.constants.toastr.title.error);
                    },
                    complete: function () {
                        $("#InitRequestModal").modal('hide');
                        btn.removeLoader();
                    }
                });
            }
        });
    };

    var events = {
        datatable_init: function () {
            private.objects["tbl-data"].on("click", ".detail",
                function () {
                    var studentExperienceId = $(this).data("id");
                    
                    $.ajax({
                        url: `/alumno/informes/detalle-informe-practica/${studentExperienceId}`.proto().parseURL(),
                        type: "GET",
                        success: function (data) {
                            $("#frm-detail input[id='Company']").val(data.companyName);
                            $("#frm-detail input[name='Position']").val(data.position);
                            $("#frm-detail input[id='Area']").val(data.area);
                            $("#frm-detail textarea[id='Description']").html(data.description);
                            $("#frm-detail input[id='StartDate']").val(data.startDate);
                            $("#frm-detail input[name='EndDate']").val(data.endDate);        
                        }
                    });
                    $("#DetailModal").modal('show');

                });
            private.objects["tbl-data"].on("click", ".init",
                function () {                    
                    var studentExperienceId = $(this).data("id");
                    $("#frm-internship-request input[id='StudentExperienceId']").val(studentExperienceId);
                    $("#InitRequestModal").modal('show');

                });
        }

    };
    var select2 = {
        init: function () {
            $("#convalidationType").select2();
            this.convalidationType.init();
        },
        convalidationType: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: `/tipo-convalidacion-practicas/get`.proto().parseURL()
                }).done(function (data) {
                    console.log(data);
                    $("#convalidationType").select2({
                        data: data
                    });
                });
            }
        }
    };
    var dataTable = {
        init: function () {
            private.objects["tbl-data"] = $("#tbl-data").DataTable(options);
            events.datatable_init();
        }
    };
    return {
        init: function () {
            select2.init();
            inputs.init();
            dataTable.init();
            validate();
        }
    }
}();
$(function () {
    InitApp.init();
});
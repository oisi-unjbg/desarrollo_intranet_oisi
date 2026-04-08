var InitApp = function () {
    var table = null;
    var datatable = {
        students: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/admin/importar-egresados/estudiantes/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.searchValue = $("#search").val();
                    }
                },
                pageLength: 25,
                orderable: [],
                columns: [
                    {
                        title: "Dni",
                        data: "dni"
                    },
                    {
                        title: "Apellido Paterno",
                        data: "paternalSurname"
                    },
                    {
                        title: "Apellido Materno",
                        data: "maternalSurname"
                    },
                    {
                        title: "Nombres",
                        data: "name"
                    },
                    {
                        title: "Cod. Alumno",
                        data: "userName"
                    },
                    {
                        title: "Semestre Ingreso",
                        data: "admissionTerm"
                    },
                    {
                        title: "Semestre Egreso",
                        data: "graduationTerm"
                    },
                    {
                        title: "Teléfono",
                        data: "phoneNumber"
                    },
                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#students-datatable").DataTable(this.options);
            },
        },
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

    return {
        init: function () {
            validate.process();
            datatable.students.init();
        }
    };
}();

$(function () {
    InitApp.init();
});
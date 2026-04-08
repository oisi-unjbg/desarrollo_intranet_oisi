var InitApp = function () {
    var select2 = {
        init: function () {
            this.terms.init();
            this.faculties.init();
            this.careers.init();
        },
        terms:{
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: `/periodos/v2/get`,
                    type: "GET"
                }).done(function (result) {
                    $("#terms").select2({
                        data: result
                    });
                });
            }
        },
        faculties: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/facultades/v2/get`,
                    type: "GET"
                }).done(function (result) {
                    $("#faculties").select2({
                        data: result
                    });
                });
            },
            events: function () {
                $("#faculties").on('change', function () {
                    $("#careers").empty();
                    $("#careers").html(`<option value="0" selected disabled>Seleccione una Escuela</option>`);
                    select2.careers.load();
                });
            }
        },
        careers: {
            init: function () {
                $("#careers").select2();

                $("#careers").prop('disabled', true);
            },
            load: function () {
                $("#careers").prop('disabled', false);
                $.ajax({
                    url: `/carreras/v2/get`,
                    type: "GET",
                    data: {
                        id : $("#faculties").val()
                    }
                }).done(function (result) {
                    $("#careers").select2({
                        data: result
                    });
                });
            }
        }
    };
    var events = {
        init: function () {
            $(".btn-find").on('click', function () {
                if ($("#terms").val() == null || $("#careers").val() == null || $("#faculties").val() == null) {
                    toastr.error("Debe seleccionar todas las opciones para Generar el reporte", _app.constants.toastr.title.error);
                    return;
                }
                //Download Report
                var $btn = $(this);
                $btn.addLoader();
                $.fileDownload(`/reporte/matricula-alumnos/mencion/download`.proto().parseURL(),
                    {
                        httpMethod: 'GET',
                        data : {
                            termId: $("#terms").val(),
                            facultyId: $("#faculties").val(),
                            careerId: $("#careers").val()
                        },
                        successCallback: function (url) {
                            $btn.removeLoader();
                            toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                    }
                });
            });

            $(".btn-view").on('click', function () {
                if ($("#terms").val() == null || $("#careers").val() == null || $("#faculties").val() == null) {
                    toastr.error("Debe seleccionar todas las opciones para Generar el reporte", _app.constants.toastr.title.error);
                    return;
                }
                $.ajax({
                    url: `/reporte/matricula-alumnos/test`,
                    type: "GET",
                    data: {
                        termId: $("#terms").val(),
                        facultyId: $("#faculties").val(),
                        careerId: $("#careers").val()
                    }
                })
            });
        }
    };
    return {
        init: function () {
            select2.init();
            events.init();
        }
    }
}();

$(function () {
    InitApp.init();
})
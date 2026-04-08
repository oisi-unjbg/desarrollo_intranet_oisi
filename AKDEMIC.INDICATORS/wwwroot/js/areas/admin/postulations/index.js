var Postulations = function() {

    var postulantsDatatable = null;
    var termInit = false;
    var careerInit = false;

    var options = {
        responsive: true,
        processing: true,
        serverSide: false,
        ajax: {
            url: "/admin/postulaciones/get".proto().parseURL(),
            data: function (d) {
                d.termId = $(".select2-terms").val();
                d.facultyId = $(".select2-faculties").val();
                d.careerId = $(".select2-careers").val();
            }
        },
        columns: [
            { title: "Nombre", data: "fullName" },
            { title: "DNI", data: "document" },
            { title: "Escuela Profesional", data: "career.name" },
            { title: "Facultad", data: "career.faculty.name" }
        ]
    };

    var select2 = {
        init: function() {
            this.terms.init();
            this.faculties.init();
            this.careers.eventsInit();
        },
        terms: {
            init: function() {
                $.ajax({
                    url: "/periodos/get".proto().parseURL()
                }).done(function(result) {
                    $(".select2-terms").select2({
                        data: result.items
                    }).on("change",
                        function() {
                            datatable.init();
                        });
                    if (result.selected) {
                        $(".select2-terms").val(result.selected);
                    }
                    termInit = true;
                    $(".select2-terms").trigger("change");
                });
            }
        },
        faculties: {
            init: function () {
                $.ajax({
                    url: "/facultades/get".proto().parseURL()
                }).done(function (result) {
                    $(".select2-faculties").select2({
                        data: result.items
                    }).on("change",
                        function() {
                            select2.careers.init($(this).val());
                        }).trigger("change");
                });
            }
        },
        careers: {
            init: function (facultyId) {
                $(".select2-careers").prop("disabled", true);
                $.ajax({
                    url: `/carreras/get?id=${facultyId}`.proto().parseURL()
                }).done(function (result) {
                    result.items.push({
                        id: _app.constants.guid.empty,
                        text: "Todas"
                    });
                    $(".select2-careers").select2({
                        data: result.items
                    });

                    if (result.items.length > 1) {
                        $(".select2-careers").prop("disabled", false);
                    }

                    careerInit = true;
                    $(".select2-careers").trigger("change");
                });
            },
            eventsInit: function() {
                $(".select2-careers").on("change",
                    function () {
                        datatable.init();
                    });
            }
        }
    }

    var datatable = {
        init: function () {
            if (careerInit && termInit) {
                if (postulantsDatatable === null)
                    postulantsDatatable = $("#postulants-datatable").DataTable(options);
                else
                    postulantsDatatable.ajax.reload();
            }
        }
    }

    var events = {
        init: function() {
            $(".btn-excel").on("click",
                function() {
                    var $btn = $(this);
                    $btn.addLoader();
                    $.fileDownload(
                            `/admin/postulaciones/descargar/get?termId=${$(".select2-terms").val()}&facultyId=${
                            $(".select2-faculties").val()}&careerId=${$(".select2-careers").val()}`.proto().parseURL())
                        .always(function() {
                            $btn.removeLoader();
                        }).done(function() {
                            toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                        }).fail(function() {
                            toastr.error("No se pudo descargar el archivo", "Error");
                        });
                    return false;
                });
        }
    };

    return {
        init: function () {
            events.init();
            select2.init();
        }
    }
}();

$(function() {
    Postulations.init();
});
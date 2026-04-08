const Info = function () {

    var TemplateId = $("#templateId").val();
    var ToUserId = $("#toUserId").val();

    var view = {
        load: function (fromRoleId, sectionId) {
            mApp.block("#result", {
                message: "Cargando resultados..."
            });

            $.ajax({
                url: `/admin/evaluacion-desempenio/usuarios-evaluados/${TemplateId}/${ToUserId}/detalle/${fromRoleId}/seccion/${sectionId}`,
                type: "GET",
                dataType : "HTML"
            })
                .done(function (e) {
                    $("#result").html(e);
                });
        }
    };

    var select = {
        init: function () {
            mApp.block("#result", {
                message: "Cargando resultados"
            });

            $.ajax({
                url: "/evaluacion-desempenio/roles",
                type: "GET"
            })
                .done(function (e) {
                    $("#select_rol").select2({
                        placeholder: "Seleccionar rol",
                        data : e.items
                    }).trigger("change");
                });

            $.ajax({
                url: `/get-secciones-cursos-docente/${ToUserId}?evaluationId=${TemplateId}`,
                type : "GET"
            })
                .done(function (e) {
                    $("#select_section").select2({
                        placeholder: "Seleccionar sección",
                        data: e
                    });
                })

            $("#select_rol").on("change", function () {
                var val = $(this).val();
                var rolName = $(this).select2('data')[0].text;
                var section = null;
                if (rolName === "Alumnos") {
                    $("#container_select_section").removeClass("d-none");
                    section = $("#select_section").val();
                } else {
                    $("#container_select_section").addClass("d-none");
                }
                view.load(val, section);
            });

            $("#select_section").on("change", function () {
                var val = $("#select_rol").val();
                var rolName = $("#select_rol").select2('data')[0].text;
                var section = null;
                if (rolName === "Alumnos") {
                    $("#container_select_section").removeClass("d-none");
                    section = $("#select_section").val();
                } else {
                    $("#container_select_section").addClass("d-none");
                }
                view.load(val, section);
            });
        }
    };

    var events = {
        init: function () {
            $("#btn_export_by_criterion").on("click", function () {
                var $btn = $(this);
                $btn.addLoader();

                var url = `/admin/evaluacion-desempenio/exportar-resultado-docente-criterios-pdf`;

                $.fileDownload(url, {
                    httpMethod: 'POST',
                    dataType: "json", // data type of response
                    contentType: "application/json",
                    data: {
                        EvaluationId: TemplateId,
                        TeacherId: ToUserId,
                        GraphSVG: CurrentSvgGraph
                    },
                    successCallback: function () {
                        $btn.removeLoader();
                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                    },
                    failCallback: function (responseHtml, url) {
                        toastr.error("No se pudo descargar el archivo", "Error");
                    }
                });
            });
        }
    }

    return {
        init: function () {
            events.init();
            select.init();
        }
    }
}();

$(function () {
    Info.init();
});

var InitApp = function () {

    var datatable = {
        modalities: {
            object: null,
            options: {
                ajax: {
                    url: "/admision/aprobacion-manual/get".proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        delete data.columns;
                        data.search = $("#search").val();
                        data.applicationTermId = $("#termId").val();
                    }
                },
                columns: [
                    {
                        data: "applicationTerm",
                        title: "Proceso Admisión"
                    },
                    {
                        data: "career",
                        title: "Escuela Profesional"
                    },
                    {
                        data: "admissionType",
                        title: "Modalidad"
                    },
                    {
                        data: "postulants",
                        title: "Postulantes"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        width: "240px",
                        render: function (data) {
                            var template = "";

                            var url = `/admision/aprobacion-manual/detalle/${data.applicationTermId}/${data.careerId}/${data.admissionTypeId}`;

                            template += `<a class="btn btn-brand m-btn btn-sm m-btn--icon btn-manage" href="${url}"><span><i class="la la-gear"></i><span>Gestionar</span></span></a> `;
                            
                            return template;
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
           
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.terms.reload();
            });
        }
    };

    var select = {
        applicationTerms: {
            init: function () {
                $.ajax({
                    url: "/periodos-admision/get"
                }).done(function (result) {
                    $(".select2-terms").select2({
                        placeholder: "Seleccione Proceso",
                        data: result.items
                    });

                    datatable.modalities.init();

                    $(".select2-terms").on("change", function () {
                        datatable.modalities.reload();
                    });
                });
            }
        }
    };

    return {
        init: function () {
            //datatable.modalities.init();
            select.applicationTerms.init();
            search.init();
        }
    };
}();

$(function () {
    InitApp.init();
});
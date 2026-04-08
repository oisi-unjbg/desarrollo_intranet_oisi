var InitApp = function () {
    var options = {
        data: {
            source: {
                read: {
                    method: "GET",
                    url: null
                }
            }
        },
        columns: [
            {
                field: "order",
                title: "#",
                width: 50,
                template: function (row, index) {
                    return index + 1;
                }
            },
            {
                field: "dni",
                title: "DNI"
            },
            {
                field: "name",
                title: "Postulante"
            },
            {
                field: "career",
                title: "Escuela Profesional"
            },
            {
                field: "score",
                title: "Puntaje"
            },
            {
                field: "meritOrder",
                title: "Mérito"
            },
            {
                field: "condition",
                title: "Estado",
                //template: function (row) {
                //    if (row.accepted) return '<span class="m-badge m-badge--success m-badge--wide">Admitido</span>';
                //    else return '<span class="m-badge m-badge--danger m-badge--wide">No admitido</span>';
                //}
            }
        ]
    }

    var select = {
        init: function () {
            select.admissionType.init();
        },
        career: {
            init: function () {
                return $.ajax({
                    url: "/admision/no-regular/carreras/get".proto().parseURL()
                }).done(function (data) {
                                    
                    $("#career_list").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });

                    $("#career_list").on("change", function () {
                        datatable.load();
                    });

                    data.items.shift();
                    $("#reportCareers").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                });
            }
        },
        admissionType: {
            init: function() {
                $.ajax({
                    url: "/tiposadmision/get".proto().parseURL()
                }).done(function (data) {
                    $("#admissiontype_list").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                });
            }
        }
    }

    var datatable = {
        object: null,
        init: function () {
            $.when(select.career.init()).done(function () {
                console.log("entro");
                datatable.load();
            });
        },
        //reload: function () {
        //    datatable.object.reload();
        //},
        load: function () {
            options.data.source.read.url = `/resultados-admision/get/${$("#career_list").val()}`.proto().parseURL();
            if (datatable.object !== null && datatable.object !== undefined) datatable.object.destroy();
            datatable.object = $(".m-datatable").mDatatable(options);
        }
    }

    var results = {
        init: function() {
            $(".publish").on("click", function (e) {
                results.swal();
            });
        },
        swal: function() {
            swal({
                title: "Publicación de resultados",
                text: "Los resultados serán publicados en el portal web de la institución. Una vez publicado, el estado de los postulantes no podrá ser modificado.",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Publicar",
                confirmButtonClass: "btn btn-success m-btn m-btn--custom",
                cancelButtonText: "Cancelar",
                showLoaderOnConfirm: true,
                preConfirm: () => {
                    return new Promise((resolve) => {
                        $.ajax({
                            url: "/admision/resultados/publicar".proto().parseURL(),
                            type: "POST"
                        }).done(function () {
                            swal({
                                title: "Publicación satisfactoria",
                                text: "Se ha publicado los resultados de manera satisfactoria",
                                type: "success",
                                confirmButtonText: "Entendido"
                            });
                        }).fail(function (e) {
                            if (e.responseText !== null && e.responseText !== "")
                                swal({
                                    title: "Publicación fallida",
                                    text: e.responseText,
                                    type: "error",
                                    confirmButtonText: "Entendido"
                                });
                            else {
                                swal.close();
                                toastr.error(_app.constants.toastr.message.error.task, "Error");
                            }
                        });
                    });
                },
                allowOutsideClick: () => !swal.isLoading()
            });
        }
    }

    return {
        init: function () {
            select.init();
            datatable.init();
            results.init();
        }
    }
}();

jQuery(document).ready(function () {
    InitApp.init();
});

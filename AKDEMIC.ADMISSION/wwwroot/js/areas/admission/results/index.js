var InitApp = function () {
    var datatable = {
        object: null,
        options: {
            ajax: {
                url: "/admision/resultados/get".proto().parseURL(),
                type: "GET",
                data: function (data) {
                    delete data.columns;
                    data.applicationTermId = $("#applicationTerm_select").val();
                    data.careerId = $("#career_select").val();
                    data.search = $("#search").val();
                }
            },
            columns: [
                {
                    data: null,
                    title: "#",
                    render: function (data, type, full, meta) {
                        return (meta.row + 1);
                    }
                },
                {
                    data: "dni",
                    title: "Documento"
                },
                {
                    data: "name",
                    title: "Postulante"
                },
                {
                    data: "career",
                    title: "Escuela Profesional"
                },
                {
                    data: "score",
                    title: "Puntaje"
                },
                {
                    data: "meritOrder",
                    title: "Mérito"
                },
                {
                    data: "condition",
                    title: "Estado",
                }
            ]
        },
        init: function () {
            this.object = $("#data-table").DataTable(this.options);

            $("#data-table").on("click", ".btn-edit", function (e) {
                var object = $(this).data("object");
                object = object.proto().decode();
                form.edit.load(object);
            });

            $("#data-table").on("click", ".btn-detail", function (e) {
                var object = $(this).data("object");
                object = object.proto().decode();
                form.detail.load(object);
            });

            $("#data-table").on("click", ".btn-delete", function (e) {
                var id = $(this).data("id");
                form.delete.load(id);
            });
        },
        reload: function () {
            this.object.ajax.reload();
        }
    };

    var select = {
        init: function () {
            select.admissionType.init();
            select.applicationTerm.init();
            select.career.init();
        },
        applicationTerm: {
            init: function () {
                $.ajax({
                    url: "/periodos-admision/get".proto().parseURL()
                }).done(function (data) {
                    $("#applicationTerm_select").select2({
                        placeholder: "Procesos de admisión",
                        data: data.items,
                        selected: data.selected
                    })
                        .val(data.selected)
                        .trigger("change");

                    $("#reportApplicationTerm").select2({
                        placeholder: "Procesos de admisión",
                        data: data.items,
                        selected: data.selected
                    })
                        .val(data.selected);

                    select.applicationTerm.events();

                    $("#reportApplicationTerm").trigger("change");
                    datatable.init();
                });
            },
            events: function () {
                $("#applicationTerm_select").on("change", function () {
                    datatable.reload();
                });

                $("#reportApplicationTerm").on("change", function () {
                    var applicationTermId = $("#reportApplicationTerm").val();

                    select.career.load(applicationTermId);
                    select.admissionType.load(applicationTermId);
                });
            }
        },
        career: {
            init: function () {
                $("#reportCareers").select2({
                    minimumResultsForSearch: 10
                });

                $.ajax({
                    url: "/admision/no-ordinaria/carreras/get".proto().parseURL()
                })
                    .done(function (data) {

                        $("#career_select").select2({
                            data: data.items,
                            minimumResultsForSearch: 10
                        });

                        $("#career_select").on("change", function () {
                            datatable.reload();
                        });

                        data.items.shift();
                    });
            },
            load: function (applicationTermId) {
                $.ajax({
                    url: `/periodo-admision/${applicationTermId}/carreras/get`.proto().parseURL()
                }).done(function (data) {
                    $("#reportCareers").empty();
                    $("#reportCareers").select2({
                        placeholder: "Seleccione una Escuela",
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                });
            }
        },
        admissionType: {
            init: function () {
                $("#admissiontype_list").select2({
                    minimumResultsForSearch: -1
                });

                //$.ajax({
                //    url: "/tiposadmision/get".proto().parseURL()
                //}).done(function (data) {
                //    $("#admissiontype_list").select2({
                //        data: data.items,
                //        minimumResultsForSearch: -1
                //    });
                //});
            },
            load: function (applicationTermId) {
                $.ajax({
                    url: `/periodo-admision/${applicationTermId}/modalidades/get`.proto().parseURL()
                }).done(function (data) {
                    $("#admissiontype_list").empty();
                    $("#admissiontype_list").select2({
                        placeholder: "Seleccione una modalidad",
                        data: data.items,
                        minimumResultsForSearch: -1
                    });
                });
            }
        }
    };
    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.reload();
            });
        }
    };

    var results = {
        init: function () {
            $(".publish").on("click", function (e) {
                results.swal();
            });
        },
        swal: function () {
            swal({
                title: "Publicación de resultados",
                text: "Los resultados del proceso seleccionado serán publicados en el portal web de la institución. Una vez publicados, el estado de los postulantes no podrá ser modificado.",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Publicar",
                confirmButtonClass: "btn btn-success m-btn m-btn--custom",
                cancelButtonText: "Cancelar",
                showLoaderOnConfirm: true,
                preConfirm: () => {
                    return new Promise((resolve) => {
                        $.ajax({
                            url: ("/admision/resultados/publicar?applicationTermId=" + $("#applicationTerm_select").val()).proto().parseURL(),
                            type: "POST"
                        }).done(function () {
                            swal({
                                title: "Publicación satisfactoria",
                                text: "Se han publicado los resultados de manera satisfactoria",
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

    var formConstany = function () {
        $("#form-constancy").validate({
            submitHandler: function (form) {         

                var btn = $(form).find('button[type="submit"]');            
                btn.addLoader();
                $.fileDownload(`/admision/resultados/constancia`, {
                    data: {
                        applicationTermId: $("#reportApplicationTerm").val(),
                        careerId: $("#reportCareers").val(),
                        admissionTypeId: $("#admissiontype_list").val() 
                    }
                }).done(function () {
                        btn.removeLoader();
                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                    }).fail(function (e) {
                        btn.removeLoader();
                        toastr.error("No se pudo descargar el archivo", "Error");
                    });

            }
            
        });
    };

    return {
        init: function () {
            select.init();
            search.init();
            results.init();
            formConstany();
        }
    };
}();

$(function () {
    InitApp.init();
});
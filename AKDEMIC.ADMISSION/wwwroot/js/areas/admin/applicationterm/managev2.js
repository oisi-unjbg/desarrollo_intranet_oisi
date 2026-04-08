var manage = function () {

    var ApplicationTermId = $("#ApplicationTermId").val();

    var datatable = {
        modalities: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/procesos-admision/gestion/${$("#ApplicationTermId").val()}/get`.proto().parseURL(),
                    data: function (data) {
                        delete data.columns;
                        data.searchValue = $("#search").val();
                        //data.isAllChecked = $("#checkall").is(":checked") ? true : false;
                        data.type = $("#Type").val();
                    },
                },
                pageLength: 10,
                columns: [
                    {
                        data: "abreviation",
                        title: "Abreviación"
                    },
                    {
                        data: "name",
                        title: "Nombre"
                    },
                    {
                        data: "resolution",
                        title: "Resolución"
                    },
                    {
                        data: "resolutionDate",
                        title: "Fecha de resolución"
                    },
                    {
                        data: null,
                        title: "Tipo",
                        textAlign: "center",
                        render: function (row) {
                            var status = {
                                "1": { "title": "Ordinaria", "class": " m-badge--success" },
                                "2": { "title": "Extraordinaria", "class": " m-badge--metal" },
                                "0": { "title": "No Especificado", "class": " m-badge--warning" }
                            };
                            return '<span class="m-badge ' + status[row.type.toString()].class + ' m-badge--wide">' + status[row.type.toString()].title + "</span>";
                        }
                    },
                    {
                        data: null,
                        sortable: false,
                        filterable: false,
                        title: "Quitar/Agregar",
                        render: function (row) {
                            var template = "";
                            var checked = '';
                            if (row.checked) {
                                checked = 'checked="checked"';
                            }

                            template += ` <span class="m-switch">
                                <label>
                                    <input type="checkbox" ${checked} class="checkbox-status" data-id="${row.id}">
                                    <span></span>
                                </label>
                            </span>`;
                            return template;
                        }
                    }
                ]
            },
            events: {
                onAddModality: function () {
                    $("#data-table").on("change", ".checkbox-status", function () {
                        var $obj = $(this);
                        var currentValue = $obj.is(":checked");

                        mApp.block("#data-table", {
                            message : "Procesando solicitud..."
                        });

                        var id = $(this).data("id");
                        $.ajax({
                            url: `/admin/procesos-admision/gestion/${ApplicationTermId}/asignar-remover-modalidad?admissionTypeId=${id}`,
                            type : "POST"
                        })
                            .done(function () {
                                toastr.success("Modalidad agregada con éxito", "Hecho!");
                                datatable.aggregates.reload();
                            })
                            .fail(function (e) {
                                $obj.prop("checked", !currentValue);
                                toastr.error(e.responseText, "Error!");
                            })
                            .always(function () {
                                mApp.unblock("#data-table");
                            })
                    });
                },
                init: function () {
                    this.onAddModality();
                }
            },
            reload: function () {
                datatable.modalities.object.ajax.reload();
            },
            init: function () {
                datatable.modalities.object = $("#data-table").DataTable(datatable.modalities.options);
                datatable.modalities.events.init();
            }
        },
        campuses: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/procesos-admision/gestion/campuses/${$("#ApplicationTermId").val()}/get`.proto().parseURL(),
                    data: function (data) {
                        delete data.columns;
                    },
                },
                pageLength: 10,
                columns: [
                    {
                        data: "campusCode",
                        title: "Código"
                    },
                    {
                        data: "campusName",
                        title: "Nombre"
                    },
                    {
                        data: "campusDistrict",
                        title: "Distrito"
                    },
                    {
                        data: null,
                        sortable: false,
                        filterable: false,
                        title: "Para examen",
                        render: function (data) {
                            var template = "";
                            var checked = '';
                            if (data.forExam) {
                                checked = 'checked="checked"';
                            }

                            template += ` <span class="m-switch">
                                <label>
                                    <input type="checkbox" ${checked} class="checkbox-status" data-id="${data.id}" data-type="1">
                                    <span></span>
                                </label>
                            </span>`;
                            return template;
                        }
                    },
                    {
                        data: null,
                        sortable: false,
                        filterable: false,
                        title: "Para postular",
                        render: function (data) {
                            var template = "";
                            var checked = '';
                            if (data.toApply) {
                                checked = 'checked="checked"';
                            }

                            template += ` <span class="m-switch">
                                <label>
                                    <input type="checkbox" ${checked} class="checkbox-status" data-id="${data.id}" data-type="2">
                                    <span></span>
                                </label>
                            </span>`;
                            return template;
                        }
                    }
                ]
            },
            events: function() {
                $("#data-table-aplicationtermcampuses").on("change", ".checkbox-status", function () {
                    var $obj = $(this);
                    var currentValue = $obj.is(":checked");

                    mApp.block("#data-table-aplicationtermcampuses", {
                        message: "Procesando solicitud..."
                    });

                    var id = $(this).data("id");
                    var type = $(this).data("type");
                    $.ajax({
                        url: `/admin/procesos-admision/gestion/campuses/${ApplicationTermId}/asignar-remover-campus?examCampusId=${id}&type=${type}`,
                        type: "POST"
                    })
                        .done(function () {
                            //toastr.success("Campus agregado con éxito", "Hecho!");
                            //datatable.campuses.reload();
                        })
                        .fail(function (e) {
                            $obj.prop("checked", !currentValue);
                            toastr.error(e.responseText, "Error!");
                        })
                        .always(function () {
                            mApp.unblock("#data-table-aplicationtermcampuses");
                        })
                });
            },
            reload: function () {
                datatable.campuses.object.ajax.reload();
            },
            init: function () {
                datatable.campuses.object = $("#data-table-aplicationtermcampuses").DataTable(datatable.campuses.options);
                datatable.campuses.events();
            }
        },
        aggregates: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/procesos-admision/gestion/${ApplicationTermId}/get-agregados-datatable`,
                    type: "GET"
                },
                columns: [
                    {
                        data: "abreviation",
                        title: "Abreviación"
                    },
                    {
                        data: "name",
                        title: "Nombre"
                    },
                    {
                        data: null,
                        title: "Tipo",
                        textAlign: "center",
                        render: function (row) {
                            var status = {
                                "1": { "title": "Ordinaria", "class": " m-badge--success" },
                                "2": { "title": "Extraordinaria", "class": " m-badge--metal" },
                                "0": { "title": "No Especificado", "class": " m-badge--warning" }
                            };
                            return '<span class="m-badge ' + status[row.type.toString()].class + ' m-badge--wide">' + status[row.type.toString()].title + "</span>";
                        }
                    },
                ]
            },
            reload: function () {
                datatable.aggregates.object.ajax.reload();
            },
            init: function () {
                datatable.aggregates.object = $("#data-table2").DataTable(datatable.aggregates.options);
            }
        },
        files: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/procesos-admision/archivos-cargados/get",
                    type: "GET",
                    data: function (data) {
                        data.applicationTermId = $("#ApplicationTermId").val();
                    }
                },
                columns: [
                    {
                        title: "Fec. Creación",
                        data: "createdAt"
                    },
                    {
                        title: "Tipo",
                        data: "type"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        render: function (row) {
                            var tpm = `<a href="/documentos/${row.url}" target="_blank" class="btn btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-download"></i></a>`;
                            return tpm;
                        }
                    }
                ]
            },
            reload: function () {
                datatable.files.object.ajax.reload();
            },
            init: function () {
                datatable.files.object = $("#datatable-file").DataTable(datatable.files.options);
            }
        },
        init: function () {
            datatable.campuses.init();
            datatable.modalities.init();
            datatable.files.init();
            datatable.aggregates.init();
        }
    }

    var select = {
        type: {
            init: function () {
                $("#Type").select2({
                    minimumResultsForSearch: -1
                });

                $("#Type").on("change", function () {
                    datatable.modalities.reload();
                });
            }
        },
        init: function () {
            select.type.init();
        }
    }

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.modalities.reload();
            })
        },
        init: function () {
            this.onSearch();
        }
    }

    var survey = {
        events: {
            pendingSurvey: function () {
                $("#btn_survey").on("click", function () {
                    swal({
                        title: "Cuestionario",
                        text: "¿Desea habilitar el cuestionario para el proceso de admisión?",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Sí",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "No",
                        showLoaderOnConfirm: true,
                        preConfirm: () => {
                            survey.modal.create.show();
                        },
                        allowOutsideClick: () => !swal.isLoading()
                    });
                })
            },
            init: function () {
                this.pendingSurvey();
            }
        },
        modal: {
            create: {
                object: $("#create-survey"),
                show: function () {
                    survey.modal.create.object.modal("show");
                },
                form: {
                    object: $("#create-survey-form").validate({
                        submitHandler: function (formElement, e) {
                            var applicationTermId = $("#ApplicationTermId").val();
                            var $btn = survey.modal.create.object.find("button[type='submit']");
                            $btn.addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                            var formData = new FormData(formElement);
                            $.ajax({
                                url: `/admin/procesos-admision/gestion/${applicationTermId}/cuestionario/crear`,
                                type: "POST",
                                data: formData,
                                contentType: false,
                                processData: false
                            }).done(function () {
                                window.location.href = `/admin/procesos-admision/gestion/${applicationTermId}/cuestionario`;
                            }).fail(function (e) {
                                $btn.removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Aceptar",
                                    text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                });
                            })
                        }
                    })
                }
            }
        },
        init: function () {
            survey.events.init();
        }
    }

    return {
        init: function () {
            survey.init();
            datatable.init();
            select.init();
            events.init();
        }
    }
}();

$(() => {
    manage.init();
});
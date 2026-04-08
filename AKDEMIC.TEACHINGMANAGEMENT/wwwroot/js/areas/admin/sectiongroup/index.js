var sectiongroup = function () {
    var datatable = {
        group: {
            object : null,
            options: {
                ajax: {
                    url: `/admin/gestion-grupos-seccion/get-grupos`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "code",
                        title: "Código"
                    },
                    {
                        data: "description",
                        title: "Descripción"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (row) {
                            var tmp = "";
                            tmp += '<button data-id="' + row.id + '" class="btn btn-primary btn-sm m-btn m-btn--icon btn-edit" title="Editar"><span><i class="la la-edit"></i><span>Editar</span></span></button>';
                            tmp += '<button data-id="' + row.id + '" class="ml-1 btn btn-danger btn-sm m-btn m-btn--icon btn-delete" title="Eliminar"><span><i class="la la-trash"></i><span>Eliminar</span></span></button>';
                            return tmp;
                        }
                    }
                ]
            },
            reload: function () {
                datatable.group.object.ajax.reload();
            },
            events: {
                onSearch: function () {
                    $("#search").doneTyping(function () {
                        datatable.group.reload();
                    });
                },
                onEdit: function () {
                    $("#group_datatable").on("click", ".btn-edit", function () {
                        var id = $(this).data("id");
                        modal.groupSection.edit.events.show(id);
                    });
                },
                onDelete: function () {
                    $("#group_datatable").on("click", ".btn-delete", function () {
                        var id = $(this).data("id");

                        swal({
                            type: "warning",
                            title: "Eliminará el grupo selecionado.",
                            text: "¿Seguro que desea eliminarlo?.",
                            confirmButtonText: "Aceptar",
                            showCancelButton: true,
                            showLoaderOnConfirm: true,
                            allowOutsideClick: () => !swal.isLoading(),
                            preConfirm: () => {
                                return new Promise(() => {
                                    $.ajax({
                                        type: "POST",
                                        url: `/admin/gestion-grupos-seccion/eliminar?id=${id}`.proto().parseURL()
                                    })
                                        .done(function (data) {
                                            datatable.group.reload();
                                            swal({
                                                type: "success",
                                                title: "Completado",
                                                text: "Grupo eliminado satisfactoriamente.",
                                                confirmButtonText: "Aceptar"
                                            });
                                        })
                                        .fail(function (e) {
                                            swal({
                                                type: "error",
                                                title: "Error",
                                                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                                confirmButtonText: "Aceptar",
                                                text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                            });
                                        });
                                });
                            }
                        });
                    });
                },
                init: function () {
                    this.onSearch();
                    this.onEdit();
                    this.onDelete();
                }
            },
            init: function () {
                this.object = $("#group_datatable").DataTable(this.options);
                this.events.init();
            }
        },
        sections: {
            object : null,
            options: {
                ajax: {
                    url: `/admin/gestion-grupos-seccion/get-secciones`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.careerId = $("#select2_careerId").val();
                        data.academicProgramId = $("#select2_academicProgramId").val();
                        data.searchValue = $("#search_section").val();
                    }
                },
                columns: [
                    {
                        data: "section",
                        title: "Sección"
                    },
                    {
                        data: "course",
                        title: "Curso"
                    },
                    {
                        data: "teachersCount",
                        title: "Cant. Prof. Asignados"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (row) {
                            var tmp = "";
                            tmp += '<button data-id="' + row.id + '" class="btn btn-primary btn-sm m-btn m-btn--icon btn-edit" title="Gestionar"><span><i class="la la-edit"></i><span>Gestionar</span></span></button>';
                            return tmp;
                        }
                    }
                ]
            },
            reload: function () {
                datatable.sections.object.ajax.reload();
            },
            events: {
                onSearch: function () {
                    $("#search_section").doneTyping(function () {
                        datatable.sections.reload();
                    });
                },
                onEdit: function () {
                    $("#section_datatable").on("click", ".btn-edit", function () {
                        var id = $(this).data("id");
                        $(this).addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                        window.location.href = `/admin/gestion-grupos-seccion/asignacion/seccion/${id}`;
                    });
                },
                init: function () {
                    this.onSearch();
                    this.onEdit();
                }
            },
            init: function () {
                this.object = $("#section_datatable").DataTable(this.options);
                this.events.init();
            }
        },
        init: function () {
            this.group.init();
            this.sections.init();
        }
    };

    var events = {
        onAddGroupSection: function () {
            $("#add_group").on("click", function () {
                modal.groupSection.add.events.show();
            });
        },
        init: function () {
            this.onAddGroupSection();
        }
    };

    var select2 = {
        academicProgram: {
            load: function (careerId) {
                if (careerId === null || careerId === undefined) {
                    $("#select2_academicProgramId").select2({
                        placeholder: "Seleccionar programa de estudios"
                    });

                } else {
                    $.ajax({
                        url: `/carreras/${careerId}/programas/get`,
                        type: "GET"
                    })
                        .done(function (e) {
                            $("#select2_academicProgramId").empty();
                            e.items.unshift({
                                text: "Todos",
                                id: "0"
                            });

                            $("#select2_academicProgramId").select2({
                                placeholder: "Seleccionar programa de estudios",
                                data: e.items
                            });
                        });
                }
            },
            onChange: function () {
                $("#select2_academicProgramId").on("change", function () {
                    datatable.sections.reload();
                });
            },
            init: function () {
                this.load();
                this.onChange();
            }
        },
        career: {
            load: function () {
                $.ajax({
                    url: "/carreras/get",
                    type: "GET"
                })
                    .done(function (e) {
                        $("#select2_careerId").select2({
                            placeholder: "Seleccionar escuela profesional",
                            data: e.items
                        })
                            .on("change", function () {
                                var id = $(this).val();
                                select2.academicProgram.load(id);
                            });
                    });
            },
            onChange: function () {
                $("#select2_careerId").on("change", function () {
                    datatable.sections.reload();
                });
            },
            init: function () {
                this.load();
                this.onChange();
            }
        },
        init: function () {
            this.academicProgram.init();
            this.career.init();
        }
    };

    var modal = {
        groupSection: {
            object: $("#modal_sectiongroup"),
            add: {
                events: {
                    show: function () {
                        modal.groupSection.object.find(".modal-title").text("Agregar Grupo");
                        modal.groupSection.form.object.attr("action", "/admin/gestion-grupos-seccion/agregar");
                        modal.groupSection.object.modal("show");
                    }
                }
            },
            edit: {
                events: {
                    show: function (id) {
                        modal.groupSection.object.find(".modal-title").text("Editar Group");
                        modal.groupSection.form.object.attr("action", "/admin/gestion-grupos-seccion/editar");
                        modal.groupSection.form.object.find(":input").prop("disabled", true);
                        modal.groupSection.object.modal("show");

                        $.ajax({
                            url: "/admin/gestion-grupos-seccion/get-grupo-seccion?id="+id,
                            type: "GET"
                        })
                            .done(function (e) {
                                modal.groupSection.object.find("[name='Id']").val(e.id);
                                modal.groupSection.object.find("[name='Code']").val(e.code);
                                modal.groupSection.object.find("[name='Description']").val(e.description);
                            })
                            .always(function () {
                                modal.groupSection.form.object.find(":input").prop("disabled", false);
                            });
                    }
                }
            },
            form: {
                object: $("#form_sectiongroup"),
                validateObject : null,
                validate: function () {
                    modal.groupSection.form.validateObject = modal.groupSection.form.object.validate({
                        rules: {
                            Code: {
                                required: true,
                                maxlength : 20
                            },
                            Description: {
                                maxlength : 40
                            }
                        },
                        submitHandler: function (formElement, e) {
                            var action = $(formElement).attr("action");
                            var formData = new FormData(formElement);
                            modal.groupSection.form.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);

                            $.ajax({
                                url: action,
                                type: "POST",
                                data: formData,
                                contentType: false,
                                processData: false
                            })
                                .done(function (e) {
                                    datatable.group.reload();
                                    modal.groupSection.events.hide();
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "Grupo Agregado satisfactoriamente.",
                                        confirmButtonText: "Aceptar"
                                    });
                                })
                                .fail(function (e) {
                                    swal({
                                        type: "error",
                                        title: "Error",
                                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                        confirmButtonText: "Aceptar",
                                        text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                    });
                                })
                                .always(function () {
                                    modal.groupSection.form.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                                });
                        }
                    });
                },
                init: function () {
                    this.validate();
                }
            },
            events: {
                hide: function () {
                    modal.groupSection.object.modal("hide");
                },
                onHide: function () {
                    modal.groupSection.object.on('hide.bs.modal', function (e) {
                        modal.groupSection.form.validateObject.resetForm();
                    });
                },
                init: function () {
                    this.onHide();
                }
            },
            init: function () {
                this.form.init();
                this.events.init();
            }
        },
        init: function () {
            this.groupSection.init();
        }
    };

    return {
        init: function () {
            datatable.init();
            events.init();
            modal.init();
            select2.init();
        }
    };
}();

$(function () {
    sectiongroup.init();
});
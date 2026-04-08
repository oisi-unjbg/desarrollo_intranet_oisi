var add = function () {
    var form = {
        object: $("#new_scholarship"),
        events: {
            validate: function () {
                form.object.validate({
                    rules: {
                        Name: {
                            required: true,
                        },
                        Programs: {
                            required: true
                        },
                        StartDate: {
                            required: true
                        },
                        EndDate: {
                            required: true
                        },
                        TermId: {
                            required: true
                        },
                        Requirements: {
                            required: true,
                        },
                        Banner: {
                            required: true
                        }
                    },
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        form.events.submit(formElement);
                    }
                });
            },
            submit: function (formElement) {
                mApp.block("#new__portlet");
                if (datatable.files.data.length === 0) {
                    swal({
                        type: "error",
                        title: "Error!",
                        text: "Es necesario agregar por lo menos un documento de requisitos.",
                        confirmButtonText: "Aceptar"
                    });
                    mApp.unblock("#new__portlet");
                    return;
                }

                form.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);

                var formData = new FormData($(formElement)[0]);

                for (var i = 0; i < datatable.files.data.length; i++) {
                    formData.append(`Files[${i}].Name`, datatable.files.data[i].name);
                    formData.append(`Files[${i}].File.FileWrapper`, datatable.files.data[i].file);
                }

                $.ajax({
                    url: "/admin/becas/agregar",
                    type: "POST",
                    data: formData,
                    contentType: false,
                    processData: false
                })
                    .done(function (e) {
                        swal({
                            type: "success",
                            title: "Hecho!",
                            text: "La beca ha sido registrada satisfactoriamente.",
                            confirmButtonText: "Aceptar"
                        }).then(function (isConfirm) {
                            if (isConfirm) {
                                window.location.href = "/admin/becas"
                            };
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
                        mApp.unblock("#new__portlet");
                        form.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                    });
            },
            init: function () {
                this.validate();
            }
        },
        init: function () {
            form.events.init();
        }
    };

    var datatable = {
        files: {
            data: [],
            object: null,
            options: {
                dom: "<'top'i>rt<'bottom'lp><'clear'>",
                language: {
                    "sProcessing": "<div class='m-blockui' style='display: inline; background: none; box-shadow: none;'><span>Cargando...</span><span><div class='m-loader  m-loader--brand m-loader--lg'></div></span></div>",
                    "sLengthMenu": "Mostrar _MENU_ registros",
                    "sZeroRecords": "No se encontraron resultados",
                    "sEmptyTable": "Ningún dato disponible en esta tabla",
                    "sInfo": "Mostrando _START_ - _END_ de _TOTAL_ registros",
                    "sInfoEmpty": "Mostrando 0 - 0 de 0 registros",
                    "sInfoFiltered": "(filtrado de _MAX_ registros)",
                    "sInfoPostFix": "",
                    "sSearch": "Buscar:",
                    "sUrl": "",
                    "sInfoThousands": ",",
                    "sLoadingRecords": "Cargando...",
                    "oPaginate": {
                        "sFirst": "<i class='la la-angle-double-left'></i>",
                        "sLast": "<i class='la la-angle-double-right'></i>",
                        "sNext": "<i class='la la-angle-right'></i>",
                        "sPrevious": "<i class='la la-angle-left'></i>"
                    },
                    "oAria": {
                        "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                        "sSortDescending": ": Activar para ordenar la columna de manera descendente"
                    }
                },
                lengthMenu: [10, 25, 50],
                orderMulti: false,
                pagingType: "full_numbers",
                processing: true,
                responsive: true,
                serverSide: false
            },
            events: {
                onDelete: function () {
                    form.object.on("click", ".btn-delete", function () {
                        var id = $(this).data("id");
                        var trParent = $(this).parent().parent();

                        swal({
                            type: "error",
                            title: "Elimnará el archivo.",
                            text: "¿Seguro que desea eliminar el archivo seleccionado?.",
                            confirmButtonText: "Aceptar",
                            showCancelButton: true,
                        }).then(function (isConfirm) {
                            if (isConfirm.value) {
                                var file = datatable.files.data.filter((v) => v.Id === id)[0];
                                var indexOf = datatable.files.data.indexOf(file);
                                datatable.files.data.splice(indexOf, 1);
                                datatable.files.object.row(trParent).remove().draw(false);
                            }
                        });
                    });
                },
                init: function () {
                    this.onDelete();
                }
            },
            init: function () {
                datatable.files.object = $("#table_Files").DataTable(datatable.files.options);
                this.events.init();
            }
        },
        init: function () {
            this.files.init();
        }
    };

    var modal = {
        add: {
            object: $("#modal-add-file"),
            form: $("#form_add_file"),
            events: {
                validate: function () {
                    modal.add.form.validate({
                        rules: {
                            name: {
                                required: true,
                            },
                            file: {
                                required: true
                            }
                        },
                        submitHandler: function (f, e) {
                            e.preventDefault();
                            modal.add.events.submit();
                        }
                    });
                },
                submit: function () {
                    var name = modal.add.form.find("[name='name']").val();
                    var file = modal.add.form.find("[name='file']")[0].files[0];
                    var data = {
                        Id: datatable.files.data.length,
                        name: name,
                        file: file
                    };

                    datatable.files.data.push(data);
                    datatable.files.object.row.add([
                        name, `<button type='button' data-id='${data.Id}' class='btn btn-danger btn-sm m-btn--icon btn-delete'><i class='la la-trash'></i></button>`
                    ]).draw(false);

                    toastr.success("Archivo Agregado", "Hecho!");
                    modal.add.object.modal("hide");
                },
                onHidden: function () {
                    modal.add.object.on('hidden.bs.modal', function (e) {
                        $(".custom-file-label").text("Seleccionar Archivo..");
                        modal.add.form.trigger("reset");
                    });
                },
                init: function () {
                    this.validate();
                    this.onHidden();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        init: function () {
            this.add.init();
        }
    };

    var datepickers = {
        startDate: {
            init: function () {
                $("#StartDate").datepicker({
                    endDate: '+0d',
                    clearBtn: false,
                    orientation: "bottom",
                    format: _app.constants.formats.datetimepicker
                })
                    .on('changeDate', function (selected) {
                        $("#EndDate").datepicker('setStartDate', $(this).val());
                    });
            }
        },
        endDate: {
            init: function () {
                $("#EndDate").datepicker({
                    clearBtn: false,
                    orientation: "bottom",
                    format: _app.constants.formats.datetimepicker,
                    startDate: '+0d'
                });
            }
        },
        init: function () {
            this.startDate.init();
            this.endDate.init();
        }
    };

    var select2 = {
        faculties: {
            init: function () {
                $.ajax({
                    url: "/facultades/get"
                })
                    .done(function (e) {
                        $("#FacultyId").select2({
                            placeholder: "Seleccionar facultad...",
                            data : e.items
                        });

                        $("#FacultyId").on("change", function () {
                            var id = $(this).val();
                            if (id !== null && id !== undefined && id !== "") {
                                $.ajax({
                                    url: `/carreras/get?fid=${id}`
                                })
                                    .done(function (e) {
                                        $("#CareerId").empty();

                                        $("#CareerId").select2({
                                            placeholder: "Seleccionar escuela...",
                                            data: e.items,
                                            disabled: false
                                        });
                                    })
                            }
                        })
                    })
            }
        },
        career: {
            load: function () {
                $("#CareerId").select2({
                    disabled: true,
                    placeholder: "Seleccionar escuela"
                });


            },
            init: function () {
                this.load();
            }
        },
        programs: {
            init: function () {
                $("#Programs").select2({
                    placeholder: "Seleccionar programas...",
                    minimumResultsForSearch: -1
                });
            }
        },
        targets: {
            init: function () {
                $("#Target").select2({
                    placeholder: "Seleccionar...",
                    minimumResultsForSearch: -1
                });
            }
        },
        terms: {
            init: function () {
                $.ajax({
                    url: "/get/periodos",
                    type: "GET"
                })
                    .done(function (data) {
                        $("#TermId").select2({
                            placeholder: "Seleccionar periodo académico...",
                            data: data
                        });
                    });
            }
        },
        init: function () {
            select2.programs.init();
            select2.targets.init();
            select2.terms.init();
            select2.faculties.init();
            select2.career.init();
        }
    };

    var events = {
        onBack: function () {
            $("#btn-back").click(function () {
                swal({
                    type: "warning",
                    title: "¿Seguro que desea salir?",
                    text: "Los datos no han sido guardados.",
                    confirmButtonText: "Aceptar",
                    showCancelButton: true
                }).then(function (isConfirm) {
                    if (isConfirm.value) {
                        window.location.href = "/admin/becas";
                    }
                });
            });
        },
        init: function () {
            this.onBack();
        }
    };


    return {
        init: function () {
            select2.init();
            form.init();
            datepickers.init();
            modal.init();
            datatable.init();
            events.init();
        }
    };
}();

$(function () {
    add.init();
})
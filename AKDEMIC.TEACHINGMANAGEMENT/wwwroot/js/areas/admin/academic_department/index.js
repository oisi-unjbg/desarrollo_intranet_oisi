var index = function () {

    var datatable = {
        academicDepartment: {
            object : null,
            options: {
                ajax: {
                    url: "/admin/departamentos-academicos/get",
                    type: "GET",
                    data: function (data) {
                        data.searchValue = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "faculty",
                        title: "Facultad"
                    },
                    {
                        data: "name",
                        title: "Dep. Académico"
                    },
                    {
                        data: "director",
                        title: "Director",
                        render: function (row) {
                            if (row === null || row === "") {
                                return "Sin Asignar";
                            }
                            return row;
                        }
                    },
                    {
                        data: "coordinator",
                        title: "Coordinador",
                        render: function (row) {
                            if (row === null || row === "") {
                                return "Sin Asignar";
                            }
                            return row;
                        }
                    },
                    {
                        data: "secretary",
                        title: "Secretario",
                        render: function (row) {
                            if (row === null || row === "") {
                                return "Sin Asignar";
                            }
                            return row;
                        }
                    },
                    {
                        data: null,
                        title: "Opciones",
                        render: function (row) {
                            var tpm = "";
                            tpm += `<button data-id='${row.id}' class="btn btn-primary btn-sm m-btn m-btn m-btn--icon btn-assign"><span><i class="la la-edit"></i><span>Asignar Roles</span></span></button>`;
                            return tpm;
                        }
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        text: 'Excel',
                        action: function () {
                            window.open(`/admin/departamentos-academicos/get-reporte-excel`, "_blank");
                        }
                    },
                    {
                        text: 'Pdf',
                        action: function () {
                            window.open(`/admin/departamentos-academicos/get-reporte-pdf`, "_blank");
                        }
                    }
                ]
            },
            events: {
                onAssign: function () {
                    $("#ajax_data").on("click", ".btn-assign", function () {
                        var id = $(this).data("id");
                        modal.assign.show(id);
                    });
                },
                init: function () {
                    this.onAssign();
                }
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#ajax_data").DataTable(this.options);
                this.events.init();
            }
        },
        init: function () {
            this.academicDepartment.init();
        }
    };

    var modal = {
        assign: {
            object: $("#modal_assign"),
            show: function (id) {
                modal.assign.object.find("[name='AcademicDepartmentId']").val(id);
                modal.assign.object.modal("show");
                $("#upload_file_form").find(":input").attr("disabled", true);
                $.ajax({
                    type: "GET",
                    url: `/admin/departamentos-academicos/get-info?academicDepartmentId=${id}`
                })
                    .done(function (e) {
                        select.director.setvalue(e.directorData);
                        select.secretary.setvalue(e.secretaryData);
                        //select.coordinator.setvalue(e.coordinatorData);
                        $("#upload_file_form").find(":input").attr("disabled", false);
                    });
            },
            form: {
                object: $("#upload_file_form").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        var $btn = modal.assign.object.find("button[type='submit']");
                        $btn.addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                        var formData = new FormData(formElement);
                        $.ajax({
                            url: "/admin/departamentos-academicos/actualizar",
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        })
                            .done(function (data) {
                                datatable.academicDepartment.reload();
                                modal.assign.object.modal("hide");
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "Roles asignados satisfactoriamente.",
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
                                $btn.removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                            });
                    }
                })
            }
        }
    };

    var select = {
        director: {
            load: function () {
                $("#select2_director").select2({
                    ajax: {
                        url: "/profesores/get/v2",
                        delay: 250,
                        type: 'GET'
                    },
                    placeholder : "Seleccionar docente",
                    allowClear: true,
                    dropdownParent: modal.assign.object
                });
            },
            setvalue: function (data) {
                if (data.id !== null) {
                    if ($('#select2_director').find("option[value='" + data.id + "']").length) {
                        $('#select2_director').val(data.id).trigger('change');
                    } else {
                        var newOption = new Option(data.text, data.id, true, true);
                        $('#select2_director').append(newOption).trigger('change');
                    }
                } else {
                    $('#select2_director').val(null).trigger('change');
                }
            },
            init: function () {
                this.load();
            }
        },
        coordinator: {
            load: function () {
                $("#select2_coordinator").select2({
                    ajax: {
                        url: "/profesores/get/v2",
                        delay: 250,
                        type: 'GET'
                    },
                    placeholder: "Seleccionar docente",
                    allowClear: true,
                    dropdownParent: modal.assign.object
                });
            },
            setValue: function (data) {
                if (data.id !== null) {
                    if ($('#select2_coordinator').find("option[value='" + data.id + "']").length) {
                        $('#select2_coordinator').val(data.id).trigger('change');
                    } else {
                        var newOption = new Option(data.text, data.id, true, true);
                        $('#select2_coordinator').append(newOption).trigger('change');
                    }
                } else {
                    $('#select2_coordinator').val(null).trigger('change');
                }
            },
            init: function () {
                this.load();
            }
        },
        secretary: {
            load: function () {
                $("#select2_secretary").select2({
                    ajax: {
                        url: "/administrativos",
                        delay: 250,
                        type: 'GET'
                    },
                    placeholder: "Seleccionar secretario",
                    allowClear: true,
                    dropdownParent: modal.assign.object
                });
            },
            setvalue: function (data) {
                if (data.id !== null) {
                    if ($('#select2_secretary').find("option[value='" + data.id + "']").length) {
                        $('#select2_secretary').val(data.id).trigger('change');
                    } else {
                        var newOption = new Option(data.text, data.id, true, true);
                        $('#select2_secretary').append(newOption).trigger('change');
                    }
                } else {
                    $('#select2_secretary').val(null).trigger('change');
                }
            },
            init: function () {
                this.load();
            }
        },
        init: function () {
            this.director.init();
            this.secretary.init();
            this.coordinator.init();
        }
    };

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.academicDepartment.reload();
            });
        },
        init: function () {
            this.onSearch();
        }
    };

    return {
        init: function () {
            datatable.init();
            events.init();
            select.init();
        }
    };
}();

$(() => {
    index.init();
});

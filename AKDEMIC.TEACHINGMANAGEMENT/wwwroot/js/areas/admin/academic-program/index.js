var TeacherTable = function () {
    var datatable;

    var options =// getSimpleDataTableConfiguration(
    {
        ajax: {
            url: '/admin/especialidades/get'.proto().parseURL(),
            type: "GET",
            data: function (data) {
                delete data.columns;
                data.careerId = ($("#career_select").val() == _app.constants.guid.empty ? null : $("#career_select").val());
                data.search = $("#search").val();
            },
        },
        pageLength: 50,
        columns: [
            {
                data: 'careerName',
                title: 'Escuela',
                orderable: false
            },
            {
                data: 'name',
                title: 'Nombre',
                orderable: false
            },
            {
                data: 'code',
                title: 'Código',
                orderable: false
            },
            {
                data: 'isProgram',
                title: 'Es programa',
                orderable: false
                //render: function (data) {
                //    return "Si";
                //}
            },
            {
                data: null,
                title: 'Opciones',
                orderable: false,
                render: function (row) {
                    reloadDatatable.status = false;
                    var tpm = "-";

                    if (!IsCareerDirector) {
                        //tpm = '<button data-id="' + row.id + '" class="btn btn-primary btn-sm m-btn m-btn--icon btn-edit" title="Editar"><span><i class="la la-edit"></i><span>Editar</span></span></button> <button data-id="' + row.id + '" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete" title="Eliminar"><span><i class="la la-trash"></i><span>Eliminar</span></span></button>';
                        tpm = `<button data-id="${row.id}" data-obj="${row.proto().encode()}" class="btn btn-primary btn-sm m-btn m-btn--icon btn-edit" title="Editar"><span><i class="la la-edit"></i><span>Editar</span></span></button>`
                            + ` <button data-id="${row.id}" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete" title="Eliminar"><span><i class="la la-trash"></i><span>Eliminar</span></span></button>`;
                    }
                    return tpm;
                }
            }
        ],
        dom: 'Bfrtip',
        buttons: [
            {
                extend: 'excelHtml5',
                title: 'Programa Académico',
                exportOptions: {
                    columns: [0, 1, 2, 3]
                }
            },
            {
                extend: 'pdfHtml5',
                title: 'Programa Académico',
                exportOptions: {
                    columns: [0, 1, 2, 3]
                }
            }
        ]
    };//);

    var reloadDatatable = {
        status: false,
        run: function () {
            if (this.status) {
                return;
            }

            this.status = true;

            if (datatable !== null && datatable !== undefined) {
                datatable.ajax.reload();// = $("#data-table").DataTable(options);
            } else {
                datatable = $("#data-table").DataTable(options);
            }
        }
    };

    var events = {
        init: function () {
            $("body").on('click', '.btn-edit', function () {
                var aux = $(this);
                var id = aux.data('id');
                var data = $(this).data("obj");
                data = data.proto().decode();

                //$.ajax({
                //    url: `/admin/especialidades/${id}/get`,
                //    type: "get"
                //})
                //    .done((data) => {
                //        $("#uId").val(data.id);
                //        $("#uCareerId").val(data.careerId).trigger("change");
                //        $("#uName").val(data.name);
                //        $("#uCode").val(data.code);
                //        $("#uSuneduCode").val(data.suneduCode);
                //        $("#uType").val(data.type).trigger("change");
                //        //$("#edit_modal [id='uIsProgram']").val(data.isProgram);
                //        $("#edit_modal [id='uIsProgram']").bootstrapSwitch('state',  data.isProgram);//.bootstrapSwitch('setState', data.isProgram)
                //        $("#edit_modal").modal("show");
                //    });

                $("#uId").val(data.id);
                $("#uCareerId").val(data.careerId).trigger("change");
                $("#uName").val(data.name);
                $("#uCode").val(data.code);
                $("#uSuneduCode").val(data.suneduCode);
                $("#uType").val(data.type).trigger("change");
                //$("#edit_modal [id='uIsProgram']").val(data.isProgram);

                var isProgram = data.isProgram == "Si";
                $("#edit_modal [id='uIsProgram']").bootstrapSwitch('state', isProgram);//.bootstrapSwitch('setState', data.isProgram)
                $("#edit_modal").modal("show");

            });

            $("body").on('click', '.btn-delete', function () {
                var id = $(this).data('id');
                swal({
                    title: '¿Está seguro?',
                    text: "La especialidad será eliminada",
                    type: 'warning',
                    showCancelButton: true,
                    confirmButtonText: 'Sí, eliminarlo',
                    confirmButtonClass: 'btn btn-danger m-btn m-btn--custom',
                    cancelButtonText: 'Cancelar',
                    showLoaderOnConfirm: true,
                    allowOutsideClick: () => !swal.isLoading(),
                    preConfirm: () => {
                        return new Promise((resolve) => {
                            $.ajax({
                                url: `/admin/especialidades/${id}/eliminar`,
                                type: "POST",
                                success: function (result) {
                                    //datatable.reload();
                                    reloadDatatable.run();
                                    swal({
                                        type: 'success',
                                        title: 'Completado',
                                        text: 'La especialidad ha sido eliminado con éxito',
                                        confirmButtonText: 'Excelente'
                                    });
                                },
                                error: function (errormessage) {
                                    swal({
                                        type: 'error',
                                        title: 'Error',
                                        confirmButtonClass: 'btn btn-danger m-btn m-btn--custom',
                                        confirmButtonText: 'Entendido',
                                        text: 'Al parecer la especialidad tiene información relacionada'
                                    });
                                }
                            });
                        })
                    }
                });
            });

            $("#search").doneTyping(function () {
                datatable.ajax.reload();
            });
        }
    }

    var selects = {
        career: {
            init: function () {

                $.ajax({
                    url: `/solo-carreras/v2/get`.proto().parseURL()
                }).done(function (data) {
                    $("#career_select").empty();
                    $("#career_select").select2({
                        placeholder: "Seleccione una escuela",
                        data: data.items,
                        //minimumResultsForSearch: -1,
                        disabled: false
                    });
                });
                selects.career.events();

                $.ajax({
                    url: `/carreras/get`.proto().parseURL()
                }).done(function (data) {
                    $("#cCareerId").select2({
                        placeholder: "Seleccione una carrera",
                        data: data.items,
                        //minimumResultsForSearch: -1,
                        disabled: false
                    });

                    $("#uCareerId").select2({
                        placeholder: "Seleccione una carrera",
                        data: data.items,
                        //minimumResultsForSearch: -1,
                        disabled: false
                    });
                });

            },
            load: function (faculty) {
                $.ajax({
                    url: `/facultades/${faculty}/carreras/v2/get`.proto().parseURL()
                }).done(function (data) {
                    $("#career_select").empty();
                    $("#career_select").select2({
                        placeholder: "Seleccione una escuela",
                        data: data.items,
                        //minimumResultsForSearch: -1,
                        disabled: false
                    });
                });
            },
            events: function () {
                $("#career_select").on("change", function () {
                    reloadDatatable.run();
                });
            }
        },
        types: {
            init: function () {
                $("#cType").select2();
                $("#uType").select2();
            }
        },
        init: function () {
            selects.career.init();
            selects.types.init();
        }
    };

    var forms = {
        create: {
            init: function () {
                var validation = $("#create-form").validate({
                    rules: {
                        Code: {
                            required: true
                        },
                        Name: {
                            required: true
                        },
                        CareerId: {
                            required: true
                        }
                    },
                    submitHandler: function (form, e) {
                        e.preventDefault();
                        mApp.block(form);
                        $(form).ajaxSubmit({
                            success: function (data) {
                                toastr.success(data);
                                $("#create_modal").modal("hide");
                                $(".select2-careers").val(null).trigger("change");
                                //datatable.reload();
                                reloadDatatable.run();
                                validation.resetForm();
                            },
                            error: function (jqXhr) {
                                toastr.error(jqXhr.responseText);
                            },
                            complete: function () {
                                mApp.unblock(form);
                            }
                        });
                    }
                });
                $("#create_modal [id='cIsProgram']").bootstrapSwitch();
            }
        },
        edit: {
            init: function () {
                $("#edit-form").validate({
                    rules: {
                        Code: {
                            required: true
                        },
                        Name: {
                            required: true
                        },
                        CareerId: {
                            required: true
                        }
                    },
                    submitHandler: function (form, e) {
                        e.preventDefault();
                        mApp.block(form);
                        $(form).ajaxSubmit({
                            success: function (data) {
                                toastr.success(data);
                                $("#edit_modal").modal("hide");
                                //datatable.reload();
                                reloadDatatable.run();
                            },
                            error: function (jqXhr) {
                                toastr.error(jqXhr.responseText);
                            },
                            complete: function () {
                                mApp.unblock(form);
                            }
                        });
                    }
                });
                $("#edit_modal [id='uIsProgram']").bootstrapSwitch();
            }
        },
        init: function () {
            forms.create.init();
            forms.edit.init();
        }
    };

    return {
        init: function () {
            //datatable = $("#data-table").mDatatable(options);
            events.init();
            selects.init();
            reloadDatatable.run();
            forms.init();
        }
    };
}();

$(function () {
    TeacherTable.init();
});

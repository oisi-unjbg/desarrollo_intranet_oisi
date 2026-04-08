var InitApp = function () {

    var datatable = {
        object: null,
        options: {
            serverSide: false,
            ajax: {
                url: "/admin/carreras/get/".proto().parseURL(),
                data: function (data) {
                    delete data.columns;
                    data.search = $("#search").val();
                },
                dataSrc: ""
            },
            columns: [
                {
                    data: 'name',
                    title: 'Escuela Profesional',
                    searchable: true,
                    width: "200px"
                },
                {
                    data: 'careerDirector',
                    title: 'Director de Escuela',
                    orderable: false
                },
                //{
                //    data: 'academicDepartmentDirector',
                //    title: 'Director de D.A.',
                //    orderable: false
                //},
                {
                    data: 'academicCoordinator',
                    title: 'Coordinador Académico',
                    orderable: false
                },
                {
                    data: 'academicSecretary',
                    title: 'Secretario de D.E.',
                    orderable: false
                },
                {
                    data: null,
                    title: "Opciones",
                    width: "120px",
                    orderable: false,
                    render: function (data) {
                        var tpm = "";
                        tpm += `<button data-object="${data.proto().encode()}" class="btn btn-info btn-sm m-btn m-btn--icon btn-edit" title="Asignar encargados"><span><i class="la la-eye"></i><span>Asignar</span></span></button>`;
                        //tpm += `<button data-id="${data.id}" class="btn btn-success btn-sm m-btn m-btn--icon btn-history" title="Historial de Encargados"><span><i class="la la-history"></i><span>Historial</span></span></button>`;
                        return tpm;
                    }
                }
            ]
        },
        init: function () {
            this.object = $("#data-table").DataTable(this.options);

            $('#data-table').on('click', '.btn-edit', function (e) {
                var object = $(this).data("object");

                object = object.proto().decode();

                form.edit.load(object);
            });

            $('#data-table').on("click",
                ".btn-history",
                function () {
                    var id = $(this).data("id");
                    history.load(id);
                });
        },
        reload: function () {
            this.object.ajax.reload();
        }
    };

    var select2 = {
        init: function () {
            $("#cCareerDirectorSearch, #cAcademicDepartmentDirectorSearch").select2({
                minimumInputLength: 0,
            });
        },
        load: function (object) {
            var id = object.id;
            $("#cCareerDirectorSearch, #cAcademicDepartmentDirectorSearch, #cCoordinatorSearch, #cSecretarySearch").empty();

            $("#cCareerDirectorSearch, #cAcademicDepartmentDirectorSearch").select2({
                ajax: {
                    delay: 1000,
                    url: (`/profesores/get/v2`).proto().parseURL(),
                    data: function (params) {
                        var query = {
                            searchValue: params.term,
                            page: params.page || 1
                        };
                        return query;
                    }
                },
                allowClear: true,
                minimumInputLength: 0,
                placeholder: "Seleccione docente..."
            });

            $("#cCoordinatorSearch, #cSecretarySearch").select2({
                ajax: {
                    url: `/administrativos`,
                    dataType: 'json',
                    delay: 500
                },
                minimumInputLength: 2,
                allowClear: true,
                placeholder: "Seleccione personal..."
            });
        },

    };

    var form = {
        edit: {
            object: $("#edit-form").validate({
                submitHandler: function (e) {
                    mApp.block("#edit_term_modal .modal-content");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    })
                        .done(function () {
                            $(".modal").modal("hide");
                            $(".m-alert").addClass("m--hide");

                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                            datatable.reload();
                            form.edit.clear();
                        })
                        .fail(function (error) {
                            if (error.responseText !== null && error.responseText !== "") $("#edit-form-alert-txt").html(error.responseText);
                            else $("#edit-form-alert-txt").html(_app.constants.ajax.message.error);

                            $("#edit-form-alert").removeClass("m--hide").show();
                        })
                        .always(function () {
                            mApp.unblock("#edit_term_modal .modal-content");
                        });
                }
            }),
            load: function (object) {
                $("#edit_term_modal").modal("toggle");
                $('#CareerId').val(object.id);
                select2.load(object);

                if (object.academicCoordinatorId === null) {
                    $('#cCoordinatorSearch').val(null).trigger("change");

                } else {
                    var newOptionAcademicCoordinator = new Option(object.academicCoordinator, object.academicCoordinatorId, true, true);
                    if (!$('#cCoordinatorSearch').find("option[value='" + object.academicCoordinatorId + "']").length) {
                        $('#cCoordinatorSearch').append(newOptionAcademicCoordinator).trigger('change');
                    }
                }

                if (object.academicSecretaryId === null) {
                    $('#cSecretarySearch').val(null).trigger("change");

                } else {
                    var newOptionAcademicSecretary = new Option(object.academicSecretary, object.academicSecretaryId, true, true);
                    if (!$('#cSecretarySearch').find("option[value='" + object.academicSecretaryId + "']").length) {
                        $('#cSecretarySearch').append(newOptionAcademicSecretary).trigger('change');
                    }
                }

                if (object.careerDirectorId === null) {
                    $('#cCareerDirectorSearch').val(null).trigger("change");

                } else {
                    var newOptionCareerDirector = new Option(object.careerDirector, object.careerDirectorId, true, true);
                    if (!$('#cCareerDirectorSearch').find("option[value='" + object.careerDirectorId + "']").length) {
                        $('#cCareerDirectorSearch').append(newOptionCareerDirector).trigger('change');
                    } else {
                        $('#cCareerDirectorSearch').val(object.careerDirectorId).trigger('change');
                    }
                }

                if (object.academicDepartmentDirectorId === null) {
                    $('#cAcademicDepartmentDirectorSearch').val(null).trigger("change");
                } else {
                    var newOptionsAcademicDepartmentDirector = new Option(object.academicDepartmentDirector, object.academicDepartmentDirectorId, true, true);
                    if (!$('#cAcademicDepartmentDirectorSearch').find("option[value='" + object.academicDepartmentDirectorId + "']").length) {
                        $('#cAcademicDepartmentDirectorSearch').append(newOptionsAcademicDepartmentDirector).trigger('change');
                    } else {
                        $('#cAcademicDepartmentDirectorSearch').val(object.academicDepartmentDirectorId).trigger('change');
                    }
                }
            },
            clear: function () {
                form.edit.object.resetForm();
                $('#cCareerDirectorSearch').empty();
                $('#cAcademicDepartmentDirectorSearch').empty();
                $('#cCoordinatorSearch').empty();
                $('#cSecretarySearch').empty();
            }
        }
    };

    var history = {
        load: function (id) {
            $("#history_modal").modal("toggle");
            var url = `/admin/carreras/historial?id=${id}`.proto().parseURL();
            var newoptions = history.options;
            newoptions.ajax.url = url;
            if (history.object != null) {
                history.object.destroy();
            }
            history.object = $("#history_table").DataTable(newoptions);
        },
        object: null,
        options: {
            serverSide: false,
            filter: false,
            lengthChange: false,
            //pageLength: 50,
            paging: false,
            ajax: {
                url: `/admin/carreras/historial?id={id}`.proto().parseURL(),
                type: "GET"
            },
            columns: [
                {
                    data: 'date',
                    title: 'Fecha',
                },
                {
                    data: 'careerDirector',
                    title: 'Director de Escuela',
                },
                {
                    data: 'academicDepartmentDirector',
                    title: 'Director de Departamento Académico',
                },
                {
                    data: 'academicCoordinator',
                    title: 'Coordinador Académico',
                },
                {
                    data: 'academicSecretary',
                    title: 'Secretario de Dirección de Escuela',
                },
            ]
        },
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.reload();
            });

            //$('#search').keyup(function () {
            //    console.log($(this).val());
            //    datatable.object.search($(this).val()).draw();
            //});
        }

    };

    return {
        init: function () {
            select2.init();
            datatable.init();
            search.init();

            $("#exportAsPdf").on("click", function () {
                window.open((('/admin/carreras/get/pdf')).proto().parseURL(), "_blank");
            });
            $("#exportAsExcel").on("click", function () {
                window.open((('/admin/carreras/get/excel')).proto().parseURL(), "_blank");
            });
        },
        datatable: datatable
    };
}();



$(function () {
    //CareerTable.init();
    InitApp.init();
});
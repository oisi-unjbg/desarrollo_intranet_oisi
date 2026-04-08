var InitApp = function () {
    var SurveyId = $("#SurveyId").val();
    var filtersValues = {
        getGraduationTerms: function () {
            return $("#graduationTerms").val();
        }
    };
    var selection = [];
    var datatable = {
        users: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: `/admin/encuestas/enviar/usuarios/${SurveyId}/get`.proto().parseURL(),
                data: function (data) {
                    delete data.columns;
                    data.searchValue = $("#search").val();
                    data.companyId = $("#companies").val();
                    data.careerId = $("#careers").val();
                    data.rol = $("#roles").val();
                    data.status = $("#studenstates").val();
                    data.graduationTerms = JSON.stringify(filtersValues.getGraduationTerms());
                },
                pageLength: 20,
                orderable: [],
                columns: [
                    {
                        title:"#",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";
                            if (selection.includes(data.id) == true) {
                                template += `<label class="m-checkbox m-checkbox--solid m-checkbox--single m-checkbox--brand"><input type="checkbox" class="single-select" data-id="${data.id}" onchange="InitApp.select(this);" checked><span></span></label>`;
                            } else {
                                template += `<label class="m-checkbox m-checkbox--solid m-checkbox--single m-checkbox--brand"><input type="checkbox" class="single-select" data-id="${data.id}" onchange="InitApp.select(this);"><span></span></label>`;
                            }
                            return template;
                        }
                    },
                    {
                        title:"Nombre Completo",
                        data: "name",
                        orderable: false
                    },
                    {
                        title:"Usuario",
                        data: "user",
                        orderable: false
                    },
                    {
                        title:"Rol",
                        data: "role",
                        orderable: false
                    }
                ]

            }),
            init: function () {
                datatable.users.object = $("#users_table").DataTable(datatable.users.options);
            },
            reload: function () {
                datatable.users.object.ajax.reload();
            }
        }
    };
    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.users.object.ajax.reload();
            });
        }
    };
    var select2 = {
        init: function () {
            this.roles.init();
            this.studenstates.init();
            this.graduationTerms.init();
            this.companies.init();
            this.careers.init();
        },
        careers: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/carreras/v2/get`.proto().parseURL(),
                    data: {
                        facultyId: null
                    },
                }).done(function (result) {
                    $(".select2-careers").select2({
                        data: result.items
                    });

                    $(".select2-one-career").select2();
                });
            },
            events: function () {
                $(".select2-careers").on("change", function (e, state) {
                    if (typeof state != 'undefined' && state) {
                        return false;
                    }
                    datatable.users.reload();
                });
            }
        },
        roles: {
            init: function () {
                select2.roles.load();
                select2.roles.events();
            },
            load: function () {
                $.ajax({
                    url: `/rolesseleccionados/get`.proto().parseURL()
                }).done(function (result) {
                    $(".select2-roles").select2({
                        data: result.items,
                        minimumResultsForSearch: -1
                    });
                });
            },
            events: function () {
                $("#roles").on("change", function () {
                    var rolName = $("#roles option:selected").text();
                    if (rolName === _app.constants.rol.enterprise) {
                        $("#studenstate_container").css("display", "none");
                        $("#career_container").css("display", "none");
                        $("#graduationTerms_container").css("display", "none");
                        $("#company_container").css("display", "block");
                        $('#studenstates').val(_app.constants.guid.empty).trigger("change", [true]);
                        $('#careers').val(0).trigger("change", [true]);
                        $("#studenstates").prop("disabled", true);
                        select2.companies.load();
                    }
                    else if (rolName === _app.constants.rol.students) { //Alumnos
                        $("#company_container").css("display", "none");
                        $('#companies').val(_app.constants.guid.empty).trigger("change", [true]);
                        $("#studenstate_container").css("display", "block");
                        $("#studenstates").prop("disabled", false);
                        $("#career_container").css("display", "block");
                        select2.studenstates.load();
                    } else {
                        $("#company_container").css("display", "none");
                        $('#companies').val(_app.constants.guid.empty).trigger("change", [true]);
                        $("#studenstate_container").css("display", "none");
                        $("#career_container").css("display", "none");
                        $("#graduationTerms_container").css("display", "none");
                        $('#studenstates').val(_app.constants.guid.empty).trigger("change", [true]);
                        $('#careers').val(0).trigger("change", [true]);
                        $("#studenstates").prop("disabled", true);
                    }
                    datatable.users.reload();
                });
            }
        },
        companies:{
            init: function () {
                this.events();
                $("#companies").prop("disabled", true);
            },
            load: function () {
                $("#companies").prop("disabled", false);
                $.ajax({
                    url: `/empresas/get`.proto().parseURL()
                }).done(function (result) {
                    $(".select2-companies").select2({
                        data: result.items,
                        minimumResultsForSearch: -1
                    });
                });
            },
            events: function () {
                $("#companies").on("change", function (e, state) {
                    if (typeof state != 'undefined' && state) {
                        return false;
                    }
                    datatable.users.reload();
                });
            }
        },
        studenstates: {
            init: function () {
                select2.studenstates.events();
                $("#studenstates").prop("disabled", true);
            },
            load: function () {
                $("#studenstates").prop("disabled", false);
                $.ajax({
                    url: `/estadoestudiante/v2/get`.proto().parseURL()
                }).done(function (result) {
                    $(".select2-studenstates").select2({
                        data: result.items,
                        minimumResultsForSearch: -1
                    });
                });
            },
            events: function () {
                $("#studenstates").on("change", function (e, state) {
                    if (typeof state != 'undefined' && state) {
                        return false;
                    }
                    var studenStatesName = $("#studenstates option:selected").text();
                    if (studenStatesName === _app.constants.student.graduated.text) {
                        $("#graduationTerms_container").css("display", "block");
                        $("#graduationTerms").prop("disabled", false);
                        select2.graduationTerms.load();
                    } else {
                        $("#graduationTerms_container").css("display", "none");
                        $("#graduationTerms").prop("disabled", true);
                    }
                    datatable.users.reload();
                });
            }
        },
        graduationTerms: {
            init: function () {
                this.events();
                $("#graduationTerms").prop("disabled", true);
            },
            load: function () {
                $.ajax({
                    url: `/periodos/get`.proto().parseURL()
                }).done(function (result) {
                    $(".select2-graduationTerms").select2({
                        data: result.items,
                        minimumResultsForSearch: -1
                    });
                });
            },
            events: function () {
                $("#graduationTerms").on("change", function (e, state) {
                    if (typeof state != 'undefined' && state) {
                        return false;
                    }
                    datatable.users.reload();
                });
            }
        }

    };
    var selectValues = function (element) {
        $(element)
        const mode = $(element).prop('checked');
        const value = $(element).data("id");
        if (mode === true) {
            selection.push(value);
            $(".btn-send-custom").prop('disabled', false);
        }
        else {
            selection = selection.filter(function (item) {
                return item !== value;
            });
            if (selection.length === 0)
                $(".btn-send-custom").prop('disabled', true);
        }
    };
    var events = {
        init: function () {
            $(".btn-send").click(function () {
                $(".btn-send").addLoader();
                var searchTemp = $("#search").val();
                var companyTemp = $("#companies").val();
                var careerIdTemp = $("#careers").val();
                var rolTemp = $("#roles").val();
                var statusTemp = $("#studenstates").val();
                var graduationTermsTemp = JSON.stringify(filtersValues.getGraduationTerms());
                var typeTemp = $(this).data("type");
                $.ajax({
                    url: `/admin/encuestas/enviar/usuarios/${SurveyId}/${typeTemp}`.proto().parseURL(),
                    type: 'POST',
                    data: {
                        search: searchTemp,
                        careerId: careerIdTemp,
                        rol: rolTemp,
                        status: statusTemp,
                        graduationTerms: graduationTermsTemp,
                        companyId: companyTemp
                    }
                }).done(function (result) {
                    if (result > 1000) {
                        swal({
                            title: "¿Está seguro?, Se enviarán más de 1000 encuestas...",
                            text: "Las encuestas pueden tardar en ser enviadas debido a la cantidad de usuarios seleccionados."
                                + "En este caso la encuesta estará disponible para los usuarios en unas horas.",
                            type: "warning",
                            showCancelButton: true,
                            confirmButtonText: "Sí, enviar",
                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                            cancelButtonText: "Cancelar",
                            showLoaderOnConfirm: true,
                            preConfirm: () => {                               
                                return new Promise((resolve) => {
                                    toastr.success("La encuesta estará disponible en una hora", _app.constants.toastr.title.success);
                                    $(".btn-send").prop("disabled", true);
                                    $.ajax({
                                        url: `/admin/encuestas/job/enviar/usuarios/${SurveyId}/${typeTemp}`.proto().parseURL(),
                                        type: "POST",
                                        data: {
                                            search: searchTemp,
                                            careerId: careerIdTemp,
                                            rol: rolTemp,
                                            status: statusTemp,
                                            graduationTerms: graduationTermsTemp,
                                            companyId: companyTemp
                                        },
                                        async: true
                                    });
                                    setTimeout(function () { location.href = `/admin/encuestas`.proto().parseURL(); }, 3000);
                                });
                            },
                            allowOutsideClick: () => !swal.isLoading()
                        }).then((result) => {
                            if (!result.value) {
                                $(".btn-send").removeLoader();
                            }
                        });
                    } else {
                        $.ajax({
                            url: `/admin/encuestas/nojob/enviar/usuarios/${SurveyId}/${typeTemp}`.proto().parseURL(),
                            type: `POST`,
                            data: {
                                search: searchTemp,
                                careerId: careerIdTemp,
                                rol: rolTemp,
                                status: statusTemp,
                                graduationTerms: graduationTermsTemp,
                                companyId: companyTemp
                            }
                        }).done(function () {
                            location.href = `/admin/encuestas`.proto().parseURL();
                        }).fail(function () {
                            $(".btn-send").removeLoader();
                        });
                    }
                }).fail(function (error) {
                    toastr.error(error.responseText, _app.constants.toastr.title.error);
                    setTimeout(function () { location.href = `/admin/encuestas`.proto().parseURL(); }, 3000);
                });
            });

            $(".btn-send-custom").click(function () {
                if (selection.length == 0) {
                    toastr.error("Seleccione los usuarios a enviar la encuesta.", _app.constants.toastr.title.error);
                    return;
                }
                mApp.blockPage();
                $.ajax({
                    url: `/admin/encuestas/enviar/usuarios/${SurveyId}`.proto().parseURL(),
                    type: 'POST',
                    data: { list: selection }
                }).done(function (result) {
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    setTimeout(function () { location.href = `/admin/encuestas`.proto().parseURL(); }, 3000);
                }).fail(function (error) {
                    toastr.error(error.responseText, _app.constants.toastr.title.error);
                    setTimeout(function () { location.href = `/admin/encuestas`.proto().parseURL(); }, 3000);
                });
            });         
        }
    };
    return {
        init: function () {
            select2.init();
            datatable.users.init();
            search.init();
            events.init();
        },
        select: function (element) {
            selectValues(element);
        }
    };
}();

$(function () {
    InitApp.init();
});
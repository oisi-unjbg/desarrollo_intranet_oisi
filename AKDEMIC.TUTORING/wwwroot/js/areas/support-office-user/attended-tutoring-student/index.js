var TutoringStudent = function () {

    var studentsDatatable = null;

    var options = {
        responsive: true,
        processing: true,
        serverSide: true,
        searching: false,
        order: [1, 'asc'],
        dom: 'Bfrtip',
        buttons: [
            {
                text: 'Descargar Excel',
                action: function () {
                    var button = $(this)[0].node;
                    $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);
                    $.fileDownload(`/oficina-apoyo/tutorados-referidos-atendidos/get-excel`.proto().parseURL(),
                        {
                            httpMethod: 'GET',
                            data: {
                                termId: $("#term_filter").val(),
                                careerId: $("#career-filter").val(),
                                search: $("#search").val().toUpperCase(),
                            },
                            successCallback: function () {
                                toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                            }
                        }
                    ).done(function () {
                        //toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                    })
                        .fail(function () {
                            toastr.error("Error al descargar el archivo", "Error");
                        })
                        .always(function () {
                            $(button).removeClass("m-loader m-loader--right m-loader--primary").attr("disabled", false);
                        });
                }
            },
        ],
        ajax: {
            url: "/oficina-apoyo/tutorados-referidos-atendidos/get".proto().parseURL(),
            data: function (d) {
                d.termId = $("#term_filter").val();
                d.careerId = $("#career-filter").val();
                d.search = $("#search").val().toUpperCase();
                delete d.columns;
            }
        },
        columns: [
            {
                title: "Foto",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    if (row.picture)
                        tmp += `<img src="${"/imagenes/" + row.picture}" width="50px" />`;
                    else
                        tmp += `<img src="/images/demo/user.png" width="50px" />`;
                    return tmp;
                }
            },
            { title: "Nombre", data: "name" },
            { title: "DNI", data: "dni" },
            { title: "Usuario", data: "userName" },
            //{ title: "Sede", data: "campus" },
            { title: "Escuela Profesional", data: "career" },
            { title: "Ciclo", data: "currentAcademicYear" },
            //{ title: "Período de Ingreso", data: "admissionTerm" },
            { title: "Horario de Sesión", data: "session" },
            //{ title: "Aula", data: "location" },
            { title: "Tutor", data: "tutor" },
            { title: "Referido el", data: "datetime" },
            {
                title: "Opciones",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    tmp += `<button data-id="${row.studentId}" class="btn btn-info btn-sm m-btn m-btn--icon btn-detail">`;
                    tmp += `<span><i class="la la-eye"></i><span>Ver Perfil</span></span></button> `;
                    tmp += `<button data-sessionid="${row.sessionId}" data-studentid="${row.studentId}" class="btn btn-brand btn-sm m-btn m-btn--icon btn-attendance-detail">`;
                    tmp += `<span><i class="la la-eye"></i><span>Detalle de Atención</span></span></button> `;

                    tmp += `<button data-sessionid="${row.sessionId}" data-studentid="${row.studentId}" class="btn btn-brand btn-sm m-btn m-btn--icon btn-send">`;
                    tmp += `<span><i class="la la-paper-plane"></i><span>Referir</span></span></button> `;
                    return tmp;
                }
            }
        ]
    };

    var datatable = {
        init: function () {
            if (studentsDatatable === null) {
                studentsDatatable = $(".students-datatable").DataTable(options);
                this.initEvents();
            }
            else {
                studentsDatatable.ajax.reload();
            }
        },
        initEvents: function () {
            //studentsDatatable.on("click", ".btn-detail", function () {
            //    let id = $(this).data("id");
            //    location.href = `/oficina-apoyo/tutorados-referidos/${id}/detalle`.proto().parseURL();
            //});

            studentsDatatable.on("click", ".btn-detail", function () {
                var id = $(this).data("id");
                form.load.load(id);
            });

            studentsDatatable.on("click", ".btn-attendance-detail", function () {
                let sessionId = $(this).data("sessionid");
                let studentId = $(this).data("studentid");
                mApp.blockPage();
                $.ajax({
                    url: `/oficina-apoyo/tutorados-referidos-atendidos/${sessionId}/${studentId}/get`.proto().parseURL()
                }).done(function (result) {
                    $("#TutoringStudent").val(`${result.name} (DNI: ${result.dni}`);
                    $("#TutoringSession").val(result.session);
                    $("#Location").val(result.location);
                    $("#Tutor").val(result.tutor);
                    $("#Observation").val(result.observation);
                    mApp.unblockPage();
                    $("#detail-modal").modal("show");
                }).fail(function (e) {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                });
            });

            studentsDatatable.on("click", ".btn-send", function () {
                var sessionId = $(this).data("sessionid");
                var studentId = $(this).data("studentid");
                form.send.show(sessionId, studentId);
            });
        }
    };

    var validate = {
        init: function () {

            sendForm = $("#send-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.send.submit(formElement);
                }
            });
        }
    };

    var form = {
        send: {
            show: function (sessionId, studentId) {
                mApp.blockPage();
                $.ajax({
                    url: `/oficina-apoyo/tutorados-referidos/${sessionId}/${studentId}/referido/get`.proto().parseURL()
                }).always(function () {
                    mApp.unblockPage();
                }).done(function (result) {
                    $("#TutoringSessionSendId").val(sessionId);
                    $("#TutoringStudentSendId").val(studentId);
                    $("#SupportOfficeId").val(result.supportOfficeId).trigger("change");
                    $("#send-modal").modal("show");
                }).fail(function () {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                });
            },
            submit: function (formElement) {
                var data = $(formElement).serialize();
                $(formElement).find("button[type='submit']").addLoader();
                $(formElement).find("select").prop("disabled", true);
                $.ajax({
                    data: data,
                    type: "POST",
                    url: `/oficina-apoyo/tutorados-referidos/${$("#TutoringSessionSendId").val()}/${$("#TutoringStudentSendId").val()}/referido/post`.proto().parseURL()
                })
                    .always(function () {
                        $(formElement).find("button[type='submit']").removeLoader();
                        $(formElement).find("select").prop("disabled", false);
                    })
                    .done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        form.send.reset();
                        $("#send-modal").modal("hide");
                        studentsDatatable.ajax.reload();
                    })
                    .fail(function (e) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (e.responseText != null) $("#send-msg-txt").html(e.responseText);
                        else $("#send-msg-txt").html(_app.constants.ajax.message.error);
                        $("#send-msg").removeClass("m--hide").show();
                    });
            },
            reset: function () {
                let saveId1 = $("#TutoringSessionSendId").val();
                let saveId2 = $("#TutoringStudentSendId").val();
                $("#send-msg").addClass("m--hide").hide();
                $("#TutoringSessionSendId").val(saveId1).trigger("change");
                $("#TutoringStudentSendId").val(saveId2).trigger("change");
            }
        },
        load: {
            load: function (id) {
                mApp.blockPage();
                $.ajax({
                    url: `/oficina-apoyo/tutorados-referidos/${id}/${$("#term_filter").val()}/detalle`.proto().parseURL()
                })
                    .always(function () {
                        mApp.unblockPage();
                    })
                    .done(function (result) {

                        if (result.pictureUrl != null)
                            $("#current-picture").attr("src", `/imagenes/${result.pictureUrl}`);
                        else
                            $("#current-picture").attr("src", `/images/demo/user.png`);


                        $("#CareerIdDefault").val(result.careerId);
                        $("#Name").val(result.name);
                        $("#MaternalSurname").val(result.maternalSurname);
                        $("#PaternalSurname").val(result.paternalSurname);
                        $("#Dni").val(result.dni);
                        $("#Email").val(result.email);
                        $("#PhoneNumber").val(result.phoneNumber);
                        $("#PictureUrl").val(result.pictureUrl);

                        var $radios = $('input:radio[name=Sex]');
                        if ($radios.is(':checked') === false) {
                            $radios.filter('[value=1]').prop('checked', true);
                        }
                        else {
                            $radios.filter('[value=2]').prop('checked', true);
                        }

                        $("#BirthDate").val(result.birthDate);
                        $("#Address").val(result.address);
                        $("#UserName").val(result.userName);
                        $("#CareerId").val(result.careerId).trigger("change");

                        $("#perfil-modal").modal("show");
                    })
                    .fail(function () {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    });
            },
            reset: function () {
            }
        }
    };

    var select2 = {
        init: function () {
            this.supportOffices.init();
            this.careers.init();
            this.terms.init();
        },
        terms: {
            init: function () {
                $.ajax({
                    url: "/api/periodos/get".proto().parseURL()
                }).done(function (result) {
                    $(".select2-terms").select2({
                        data: result.items,
                        placeholder: "Período",
                        minimumResultsForSearch: -1
                    });
                    if (result.selected) {
                        $("#term_filter").val(result.selected).trigger("change");
                    }
                    $("#term_filter").on("change", function () {
                        datatable.init();
                    });
                    $("#term_filter").trigger("change");
                });
            }
        },
        careers: {
            init: function () {
                $.ajax({
                    url: "/api/carreras/get".proto().parseURL()
                }).done(function (result) {
                    $(".select2-careers").select2({
                        data: result.items
                    });
                    $("#career-filter").on("change", function () {
                        datatable.init();
                    });
                });
            }
        },
        supportOffices: {
            init: function () {
                $.ajax({
                    url: "/api/oficinas-de-apoyo/get".proto().parseURL()
                }).done(function (result) {
                    $("#SupportOfficeId").select2({
                        data: result.items,
                        dropdownParent: $("#send-modal .modal-body")
                    });
                });
            }
        },
    }

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.init();
            });
        }
    };
    return {
        init: function () {
            search.init();
            datatable.init();
            select2.init();
            validate.init();
        }
    }
}();

$(function () {
    TutoringStudent.init();
});
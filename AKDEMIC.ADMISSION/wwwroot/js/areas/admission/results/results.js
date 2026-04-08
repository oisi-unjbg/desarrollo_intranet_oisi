var InitApp = function () {
    var information = {
        init: function () {
            information.search();
        },
        getUserDocument: function () {
            $.ajax({
                url: `/resultados-admision/get-user-doc/${$("#document").val()}`.proto().parseURL(),
                type: "GET"
            }).done(function (data) {
                $("#user").val(data);
                $("#code_search").click();
            })
        },
        show: function (dni) {
            mApp.blockPage();

            var url = `/resultados-admision/postulante/${dni}`;

            $.ajax({
                url: url.proto().parseURL(),
                type: "GET"
            }).done(function (data) {
                $("#results-porlet").html(data);

                select.applicationTerm.load(dni);
                events.init();
            }).fail(function (e) {
                swal({
                    title: "Error",
                    text: e.responseText,
                    type: "error",
                    showConfirmButton: false
                });

                $("#results-porlet").html("");
            }).always(function () {
                mApp.unblockPage();
            });
        },
        search: function () {
            $("#code_search").on("click", function () {
                var dni = $("#user").val();
                if (dni === "") {
                    swal({
                        title: "Debe ingresar un usuario",
                        text: "Debe ingresar un código de usuario primero.",
                        type: "warning",
                        confirmButtonText: "Entendido"
                    });

                    return;
                }

                information.show(dni);
            });

            //$("#user").doneTyping(function () {
            //    var dni = $(this).val();
            //    if (dni.length > 7)
            //        information.show(dni);
            //    return;
            //});

            $('#user').keydown(function (event) {
                if (event.which == 13) {
                    var dni = $(this).val();
                    information.show(dni);
                }
            });
        }
    }

    var form = {
        reinscription: {
            object: $("#reinscription-form").validate({
                submitHandler: function (e) {
                    mApp.block("#reinscription-modal .modal-content");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function (result) {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        form.create.clear();

                        var text = "Se realizo la reinscripción satisfactoriamente en el nuevo proceso de admisión";
                        if (result.pendingPayment) {
                            text = "Se realizo la reinscripción satisfactoriamente. Deberá acercarse a realizar el pago correspondiente.";
                        }

                        swal({
                            title: "Reinscripción satisfactoria",
                            text: text,
                            type: "success",
                            confirmButtonText: "Entendido"
                        });

                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#reinscription-alert-text").html(error.responseText);
                        else $("#reinscription-alert-text").html(_app.constants.ajax.message.error);

                        $("#reinscription-alert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#reinscription-modal .modal-content");
                    });
                }
            }),
            clear: function () {
                this.object.resetForm();
            //    $("#cFacultyId").val(null).trigger("change");
            },
        }
    };

    var select = {
        applicationTerm: {
            load: function (document) {
                $.ajax({
                    url: `/periodos-admision/no-inscrito/${document}/get`.proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#reinscription-form .admissionType-select").empty();

                    $("#reinscription-form .applicationTerm-select").select2({
                        dropdownParent: $("#reinscription-form"),
                        data: result
                    });
                });
            },
            init: function () {
                $("#reinscription-form .applicationTerm-select").select2({
                    dropdownParent: $("#reinscription-form"),
                });

                $("#reinscription-form .applicationTerm-select").on("change", function () {
                    var applicationTermId = $(this).val();
                    select.admissionTypes.load(applicationTermId);
                });
            }
        },
        admissionTypes: {
            load: function (applicationTermId) {
                $.ajax({
                    url: `/periodo-admision/${applicationTermId}/modalidades/get`.proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#reinscription-form .admissionType-select").empty();
                    //$("#reinscription-form .admissionType-select").html(`<option value="0" disabled selected>Seleccione un Tipo de Postulación</option>`);

                    $("#reinscription-form .admissionType-select").select2({
                        dropdownParent: $("#reinscription-form"),
                        data: result.items
                    });
                });
            },
            init: function () {
                $("#reinscription-form .admissionType-select").select2({
                    dropdownParent: $("#reinscription-form")
                });
            }
        },
    }

    var events = {
        init: function () {
            $(".btn-reinscription").click(function () {
                var id = $(this).data("id");
                $("#reinscription-modal").modal("show");
                $("#reinscription-postulant-id").val(id);
            });
        }
    }

    return {
        init: function () {
            information.init();
            if ($("#document").val() != null && $("#document").val() != "") {
                information.getUserDocument();
            }

            select.applicationTerm.init();
            select.admissionTypes.init();
        }
    }
}();

$(function () {
    InitApp.init();
});

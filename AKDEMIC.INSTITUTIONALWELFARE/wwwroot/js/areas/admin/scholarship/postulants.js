var postulants = function () {

    var ScholarshipId = $("#ScholarshipId").val();

    var datatable = {
        postulants: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/becas/solicitudes/${ScholarshipId}/get`,
                    type: "GET",
                    data: function (data) {
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "userName",
                        title: "Usuario"
                    },
                    {
                        data: "fullName",
                        title: "Nombre Completo"
                    },
                    {
                        data: "document",
                        title: "Documento"
                    },
                    {
                        data: "career",
                        title: "Escuela Profesional"
                    },
                    {
                        data: null,
                        title: "Estado",
                        render: function (row) {
                            var template = "";
                            if (row.status == 1) {
                                template += `<span class="m-badge m-badge--info m-badge--wide">Postulado</span>`;
                            } else if (row.status == 2) {
                                template += `<span class="m-badge m-badge--success m-badge--wide">Aceptado</span>`;
                            } else {
                                template += `<span class="m-badge m-badge--danger m-badge--wide">Denegado</span>`;
                            }
                            return template;
                        }
                    },
                    {
                        data: null,
                        title: 'Opciones',
                        render: function (row) {
                            let template = "";
                            template += `<button data-id='${row.id}' data-name='${row.fullName}' class='btn btn-primary btn-sm m-btn m-btn--icon btn-detail'><span><i class='la la-edit'></i>Ver Solicitud</span></button> `;
                            return template;
                        }
                    }
                ]
            },
            events: {
                onView: function () {
                    datatable.postulants.object.on("click", ".btn-detail", function () {
                        var id = $(this).data("id");
                        var name = $(this).data("name");
                        modal.postulantDetail.events.show(id,name);
                    });
                },
                init: function () {
                    this.onView();
                }
            },
            reload: function () {
                datatable.postulants.object.ajax.reload();
            },
            init: function () {
                datatable.postulants.object = $("#datatable").DataTable(datatable.postulants.options);
                datatable.postulants.events.init();
            }
        },
        init: function () {
            datatable.postulants.init();
        }
    };

    var modal = {
        postulantDetail: {
            object: $("#modal_scholarshipstudent"),
            form: {
                object : $("#form_scholarshipstudent")
            },
            events: {
                show: function (id, studentName) {
                    modal.postulantDetail.object.find(".modal-title").text(studentName);
                    modal.postulantDetail.object.modal("show");
                    modal.postulantDetail.object.find(":input").attr("disabled", true);

                    mApp.block("#container_scholarshipstudent", {
                        message: "Cargando datos..."
                    });

                    $.ajax({
                        url: `/admin/becas/solicitudes/${ScholarshipId}/estudiante/${id}`,
                        type : "GET"
                    })
                        .done(function (e) {
                            modal.postulantDetail.object.find(":input").attr("disabled", false);
                            $("#container_scholarshipstudent").html(e);
                        })

                }
            }
        }
    }

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.postulants.reload();
            })
        },
        onAccept: function () {
            modal.postulantDetail.object.on("click", ".accept_scholarshipstudent", function () {
                var id = $("#modal_scholarshipstudent").find("[name='ScholarshipStudentId']").val();
                $("#modal_scholarshipstudent").find(":input").attr("disabled", true);

                $.ajax({
                    url: `/admin/becas/solicitudes/${id}/aprobar`,
                    type: "POST"
                })
                    .done(function () {
                        $("#modal_scholarshipstudent").find(":input").attr("disabled", true);
                        datatable.postulants.reload();
                        modal.postulantDetail.object.modal("hide");
                        swal({
                            type: "success",
                            title: "Completado",
                            text: "Solicitud aceptada.",
                            confirmButtonText: "Aceptar",
                        })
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
                        $("#modal_scholarshipstudent").find(":input").attr("disabled", false);
                    });

            })
        },
        onDeny: function () {
            modal.postulantDetail.object.on("click", ".deny_scholarshipstudent", function () {
                var id = $("#modal_scholarshipstudent").find("[name='ScholarshipStudentId']").val();
                $("#modal_scholarshipstudent").find(":input").attr("disabled", true);
                $.ajax({
                    url: `/admin/becas/solicitudes/${id}/denegar`,
                    type: "POST"
                })
                    .done(function () {
                        datatable.postulants.reload();
                        modal.postulantDetail.object.modal("hide");
                        swal({
                            type: "success",
                            title: "Completado",
                            text: "Solicitud rechazada.",
                            confirmButtonText: "Aceptar",
                        })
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
                        $("#modal_scholarshipstudent").find(":input").attr("disabled", false);
                    });
            });
        },
        init: function () {
            this.onSearch();
            this.onAccept();
            this.onDeny();
        }
    }

    return {
        init: function () {
            datatable.init();
            events.init();
        }
    }
}();

$(() => {
    postulants.init();
});
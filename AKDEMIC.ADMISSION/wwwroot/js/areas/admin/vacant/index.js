var InitApp = function () {

    var datatable = {
        careers: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/vacantes/carreras/get`.proto().parseURL(),
                    data: function (data) {
                        delete data.columns;
                        data.id = $("#select_applicationterm").val();
                        data.campus = $("#select_campus").val();
                    },
                    dataSrc: ""
                },
                serverSide: false,
                columns: [
                    {
                        data: "code",
                        title: "Código"
                    },
                    {
                        data: "career",
                        title: "Escuela Profesional"
                    },
                    {
                        data: "total",
                        title: "Total Vacantes"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (data) {
                            var url = `/admin/vacantes/agregar-vacantes/${data.id}`;
                            var html = `<a href="${url}" class="btn btn-primary btn-sm m-btn m-btn--icon btn-detail"><span><i class="la la-list"></i><span> Detalle </span></span></a> `;

                            if (data.editable) {
                                html = html + `<button data-id="${data.id}" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete" title="Eliminar"><i class="la la-trash"></i></button>`;
                            }

                            return html;
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);

                this.object.on("click", ".btn-delete", function () {
                    var id = $(this).data("id");

                    swal({
                        type: "warning",
                        title: "Remover la escuela del proceso",
                        text: "Se removerá la escuela del proceso de admisión indicado",
                        showCancelButton: true,
                        confirmButtonText: "Eliminar",
                        cancelButtonText: "Cancelar",
                        showLoaderOnConfirm: true,
                        allowOutsideClick: () => !swal.isLoading(),
                        preConfirm: () => {
                            return new Promise(() => {
                                $.ajax({
                                    type: "POST",
                                    url: `/admin/vacantes/${id}/eliminar`.proto().parseURL(),
                                })
                                    .done(function () {
                                        swal('Eliminado', 'Se elimino correctamente', 'success');
                                        datatable.careers.reload();
                                        methods.loadCareers();
                                    })
                                    .fail(function (e) {
                                        swal('Ops!', 'Ocurrio un error al eliminar', 'error');
                                    })
                                    .always(function () {
                                    });
                            });
                        }
                    });
                });
            },
            reload: function () {
                if (this.object == null) {
                    this.init();
                }
                else
                    this.object.ajax.reload();
            }
        }
    };

    var select = {
        terms: {
            init: function () {
                $.ajax({
                    url: "/periodos-admision/get".proto().parseURL()
                }).done(function (data) {
                    $("#select_applicationterm").select2({
                        data: data.items
                    });

                    $("#select_applicationterm").on("change", function () {
                        var termId = $("#select_applicationterm").val();
                        select.campus.load(termId);

                        //datatable.careers.reload();
                        //methods.loadCareers();
                    });

                    $("#select_applicationterm").trigger("change");
                    //datatable.careers.init();
                    //methods.loadCareers();
                });
            }
        },
        campus: {
            init: function () {
                $("#select_campus").select2();

                $("#select_campus").on("change", function () {
                    datatable.careers.reload();
                });

                $("#select_campus_2").select2();

                $("#select_campus_2").on("change", function () {
                    methods.loadCareers();
                });
            },
            load: function (applicationTermId) {
                $.ajax({
                    url: `/sedes-postular/${applicationTermId}/get`.proto().parseURL()
                }).done(function (data) {
                    $("#select_campus").select2({
                        data: data.items
                    });

                    $("#select_campus").trigger("change");

                    $("#select_campus_2").select2({
                        data: data.items
                    });

                    $("#select_campus_2").trigger("change");
                });
            }
        },
    };

    var methods = {
        loadCareers: function () {
            var id = $("#select_applicationterm").val();
            mApp.block("#careers");

            $.ajax({
                url: `/admin/vacantes/${id}/carreras-restantes/get`.proto().parseURL(),
                type: "GET",
                data: {
                    id: id,
                    campusId: $("#select_campus_2").val()
                }
            })
                .done(function (result) {
                    var div = "";
                    if (result.length > 0) {
                        for (var i = 0; i < result.length; i++) {
                            div += "    <div class=\"col-md-6\">";
                            div += "<div class=\"m-checkbox-inline\">";
                            div += "    <div class=\"form-group m-form__group\">";
                            div += "        <label class=m-checkbox >";
                            div += "       <input name=\"career\" type=\"checkbox\" class=\"\"  value=\"" + result[i].id + "\">";
                            div += "        <span></span>";
                            div += result[i].name + "</label>";
                            div += "    </div>";
                            div += "    </div>";
                            div += "</div>";
                        }
                    }
                    else {
                        div += "<label>Se han agregado todas las escuelas registradas</label>";
                    }
                    $("#careers").html(div);
                })
                .fail(function () {
                    toastr.error("Error al cargar las escuelas", _app.constants.toastr.title.error);
                })
                .always(function () {
                    mApp.unblock("#careers");
                });
        }
    };

    var events = {
        init: function () {
            $(".add").on('click', function () {
                var dataSend = new Array();
                var elements = document.getElementById("add-modal-form").elements;
                for (var i = 0; i < elements.length; i++) {
                    if ($(elements[i]).prop('checked')) {
                        let career = {
                            Id: $(elements[i]).val(),
                        };
                        dataSend.push(career);
                    }
                }

                if (dataSend.length === 0) {
                    toastr.error(_app.constants.toastr.message.error.create, "Debe seleccionar al menos una escuela");
                    return;
                }
                var applicationTermId = $("#select_applicationterm").val();
                var campusId = $("#select_campus_2").val();

                mApp.block("#add-modal-form");

                $.ajax({
                    url: "/admin/vacantes/agregar-carreras",
                    type: "POST",
                    data: {
                        model: dataSend,
                        applicationTermId: applicationTermId,
                        campusId: campusId
                    }
                }).done(function () {
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    datatable.careers.reload();
                    $('#all-checkbox').prop('checked', false);

                    $(".modal").modal("hide");
                    methods.loadCareers();
                }).fail(function () {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                }).always(function () {
                    mApp.unblock("#add-modal-form");
                });

            });

            $("#all-checkbox").click(function () {
                $('input:checkbox').not(this).prop('checked', this.checked);
            });
        }
    };

    return {
        init: function () {
            select.campus.init();
            select.terms.init();
            events.init();
        }
    };
}();

$(function () {
    InitApp.init();
});
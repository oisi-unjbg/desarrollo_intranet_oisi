var PreuniversitaryPostulant = function () {

    var postulantsDatatable = null;

    var inputs = {
        init: function () {
            $("#search").doneTyping(function () {
                postulantsDatatable.ajax.reload();
            });
        }
    };
    var options = {
        responsive: true,
        processing: true,
        serverSide: true,
        ajax: {
            url: "/admin/postulantes/obtener-fichas-postulantes".proto().parseURL(),
            data: function (values) {
                values.searchValue = $("#search").val();
            }
        },
        columns: [
            { title: "Periodo", data: "preuniversitaryTerm", orderable: false },
            { title: "Nombre", data: "fullName", orderable: false },
            { title: "DNI", data: "dni", orderable: false },
            { title: "Carrera", data: "career", orderable: false },
            {
                title: "Pagado",
                data: "isPaid",
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    if (row.isPaid) {
                        tmp += `<span>Si</span>`;
                    } else {
                        tmp += `<span>No</span>`;
                    }
                    return tmp;
                }
            },
            {
                title: "Puntaje", data: "finalScore", orderable: false,
                render: function (row) {
                    var tpm = "";
                    if (row === 0) {
                        tpm = "-";
                    }
                    else {
                        tpm = row;
                    }
                    return tpm;
                }
            },
            {
                title: "Estado", data: "admissionState", orderable: false,
                render: function (row) {
                    var tpm = "";
                    if (row === 0) {
                        tpm = "Pendiente";
                    }
                    else if (row === 1) {
                        tpm = "Admitido";
                    }
                    else if (row === 2) {
                        tpm = "No admitido";
                    }
                    else if (row === 3) {
                        tpm = "Aprobación manual";
                    }
                    else {
                        tpm = "-";
                    }
                    return tpm;
                }
            },
            {
                title: "Opciones",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    tmp += `<button data-id="${row.id}" class="btn btn-info btn-sm m-btn m-btn--icon btn-edit">`;
                    tmp += `<span><i class="la la-edit"></i><span>Editar</span></span></button> `;
                    //tmp += `<button data-id="${row.id}" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete">`;
                    //tmp += `<span><i class="la la-trash"></i><span>Eliminar</span></span></button>`;
                    return tmp;
                }
            }
        ]
    };

    var select = {
        init: function () {
            $.ajax({
                url: "/periodos-preuniversitarios/get",
                type: "GET"
            })
                .done(function (e) {
                    $("#select_term").select2({
                        data: e.items,
                        placeholder: "Seleccionar periodo",
                        dropdownParent: $('#upload_modal')
                    })

                    $("#select_term").val(null).trigger("change");
                })
        }
    }

    var modal = {
        upload: {
            object: $("#upload_modal"),
            form: $("#uploadForm").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                
                    var formData = new FormData(formElement);
                    $("#uploadForm").find(":input").attr("disabled", true);
                
                    $.ajax({
                        url: "/admin/postulantes/cargar-resultados",
                        method: "post",
                        data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function (e) {
                            postulantsDatatable.ajax.reload();
                            modal.upload.object.modal("hide");
                            swal({
                                type: "success",
                                title: "Completado",
                                text: "Excel cargado satisfactoriamente.",
                                confirmButtonText: "Aceptar",
                                allowOutsideClick: false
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
                            $("#uploadForm").find(":input").attr("disabled", false);
                        });
                }
            }),
            init: function () {
                modal.upload.object.on('hidden.bs.modal', function (e) {
                    modal.upload.form.resetForm();
                    $("#select_term").val(null).trigger("change");
                })
            }
        },
        init: function () {
            modal.upload.init();
        }
    }

    var datatable = {
        init: function () {
            if (postulantsDatatable === null) {
                postulantsDatatable = $(".postulants-datatable").DataTable(options);
                this.initEvents();
            }
            else {
                postulantsDatatable.ajax.reload();
            }
        },
        initEvents: function () {
            postulantsDatatable.on("click", ".btn-edit", function () {
                let id = $(this).data("id");
                form.edit.load(id);
            });
        }
    };

    var form = {
        edit: {
            load: function (id) {
                window.location.href = `/admin/postulantes/${id}/editar`.proto().parseURL();
            }
        }
    };

    return {
        init: function () {
            inputs.init();
            datatable.init();
            select.init();
            modal.init();
        }
    };
}();

$(function () {
    PreuniversitaryPostulant.init();
});
var PreuniversitaryPostulantPreRegisters = function () {

    var postulantPreRegistersDatatable = null;

    var inputs = {
        init: function () {
            $("#search").doneTyping(function () {
                postulantPreRegistersDatatable.ajax.reload();
            });
        }
    };
    var options = {
        responsive: true,
        processing: true,
        serverSide: true,
        ajax: {
            url: "/admin/postulantes/obtener-postulantes-pre-inscritos".proto().parseURL(),
            data: function (values) {
                values.searchValue = $("#search").val();
            }
        },
        columns: [
            { title: "Nombre", data: "fullName", orderable: false },
            { title: "DNI", data: "dni", orderable: false },
            { title: "Carrera", data: "career", orderable: false },
            {
                title: "Opciones",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    tmp += `<button data-id="${row.id}" class="btn btn-success btn-sm m-btn m-btn--icon btn-edit">`;
                    tmp += `<span><i class="fa fa-donate"></i><span>Pagar</span></span></button> `;
                    return tmp;
                }
            }
        ]
    };

    var datatable = {
        init: function () {
            if (postulantPreRegistersDatatable === null) {
                postulantPreRegistersDatatable = $(".postulantspreregisters-datatable").DataTable(options);
                this.initEvents();
            }
            else {
                postulantPreRegistersDatatable.ajax.reload();
            }
        },
        initEvents: function () {
            postulantPreRegistersDatatable.on("click", ".btn-edit", function () {
                let id = $(this).data("id");
                form.edit.load(id);
            });
            
        }
    };

    var form = {
        edit: {
            load: function (id) {
                swal({
                    title: "¿Está seguro de proceder con el pago?",                    
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Pagar",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar",
                    showLoaderOnConfirm: true,
                    allowOutsideClick: () => !swal.isLoading(),
                    preConfirm: () => {
                        return new Promise((resolve) => {
                            $.ajax({
                                url: `/admin/postulantes/pagar/post`.proto().parseURL(),
                                type: "POST",
                                data: {
                                    id: id
                                },
                                success: function (result) {
                                    postulantPreRegistersDatatable.ajax.reload();
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "El pago se ha realizado con éxito. Notificar al postulante que su usuario creado en el sistema tiene como usuario y contraseña su DNI",
                                        confirmButtonText: "Excelente"
                                    });
                                },
                                error: function (errormessage) {
                                    swal({
                                        type: "error",
                                        title: "Error",
                                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                        confirmButtonText: "Entendido",
                                        text: `${errormessage.responseText}`
                                    });
                                }
                            });
                        });
                    }
                });
            }
        }
    };

    return {
        init: function () {
            inputs.init();
            datatable.init();
        }
    };
}();

$(function () {
    PreuniversitaryPostulantPreRegisters.init();
});
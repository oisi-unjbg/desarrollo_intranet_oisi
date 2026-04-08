var InitApp = function () {

    var datatable = {
        postulants: {
            object: null,
            options: {
                serverSide: false,
                ajax: {
                    url: "/admision/aprobacion-manual/detalle/get".proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        delete data.columns;
                        data.applicationTermId = $("#applicationTermId").val();
                        data.careerId = $("#careerId").val();
                        data.admissionTypeId = $("#admissionTypeId").val();
                    },
                    dataSrc: ""
                },
                columns: [
                    {
                        data: "code",
                        title: "Código"
                    },
                    {
                        data: "name",
                        title: "Postulante"
                    },
                    {
                        data: "career",
                        title: "Escuela Profesional"
                    },
                    {
                        data: "score",
                        title: "Puntaje"
                    },
                    {
                        data: null,
                        title: "Admitir",
                        orderable: false,
                        width: "100px",
                        render: function (data) {
                            var template = `<button data-obj='${data.proto().encode()}' class='btn btn-success btn-sm m-btn btn-sm m-btn--icon m-btn--icon-only btn-admit'><i class="la la-check"></i></button>`;
                            return template;
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);

                this.object.on("click", ".btn-admit", function () {
                    var obj = $(this).data("obj");
                    obj = obj.proto().decode();
                    var fullName = `${obj.name}`;
                    swal({
                        title: "Aprobación manual",
                        text: `Se admitirá al postulante ${fullName} en una de las vancantes disponibles. En caso de no contar con mas vacantes, el resto de postulantes serán registrados como no admitidos.`,
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Admitir",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar",
                        showLoaderOnConfirm: true,
                        allowOutsideClick: () => !swal.isLoading(),
                        preConfirm: (data) => {
                            return new Promise(() => {
                                $.ajax({
                                    url: "/admision/aprobacion-manual/detalle/admitir".proto().parseURL(),
                                    type: "POST",
                                    data: {
                                        postulantId: obj.id
                                    },
                                    success: function (data) {
                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: "Se verificó al postulante con éxito.",
                                            confirmButtonText: "Excelente"
                                        });

                                        datatable.postulants.reload();

                                        if (data === true) {
                                            window.location.href = "/admision/aprobacion-manual".proto().parseURL();
                                        }
                                    },
                                    error: function () {
                                        swal({
                                            type: "error",
                                            title: "Error",
                                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                            confirmButtonText: "Entendido",
                                            text: "Ocurrió un problema al procesar la información"
                                        });
                                    }
                                });
                            });
                        }
                    });
                });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    return {
        init: function () {
            datatable.postulants.init();
        }
    };
}();

$(function () {
    InitApp.init();
});
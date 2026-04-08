InitApp = function () {
    var offers = {
        buildUrl: function () {
            var target = $("#target").val();
            return `/admin/gestion-de-menu/${target}/get`;
        },
        actions: function () {
            $("#events_list").on("click", ".will-delete", function () {
                var _this = $(this);
                var dataId = _this.data("id");
                swal({
                    title: "¿Está seguro?",
                    text: "El registro será eliminado.",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Sí, eliminar",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar",
                    showLoaderOnConfirm: true,
                    allowOutsideClick: () => !swal.isLoading(),
                    preConfirm: () => {
                        return new Promise(() => {

                            var target = $("#target").val();
                            var url = `/admin/gestion-de-menu/${target}/eliminar`;

                            $.ajax({
                                url: url,
                                type: "POST",
                                data: {
                                    id: dataId
                                },
                                success: function () {
                                    offers.refresh();
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "El registro ha sido eliminado con éxito",
                                        confirmButtonText: "Excelente"
                                    });
                                },
                                error: function () {
                                    swal({
                                        type: "error",
                                        title: "Error",
                                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                        confirmButtonText: "Entendido",
                                        text: "El regitro tiene información relacionada."
                                    });
                                }
                            });
                        });
                    }
                });
            });


            $("#events_list").on("click", ".will-edit", function () {
                var _this = $(this);
                var dataId = _this.data("id");
                var target = $("#target").val();
                location.href = `/admin/gestion-de-menu/${target}/editar/${dataId}`;
            });
        },
        prevandnext: function () {
            $("#events_list").on("click", "#prev", function () {
                var _this = $(this);
                var prevPage = _this.data('id') - 1;

                mApp.block("#events_list");

                $.ajax({
                    url: offers.buildUrl(),
                    data: {
                        page: prevPage
                    }
                }).done(function (data) {
                    $("#events_list").html(data);
                }).fail(function () {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                }).always(function () {
                    mApp.unblock("#events_list");
                });
            });

            $("#events_list").on("click", "#next", function () {
                var _this = $(this);
                var nextPage = _this.data('id') + 1;

                mApp.block("#events_list");

                $.ajax({
                    url: offers.buildUrl(),
                    data: {
                        page: nextPage
                    }
                }).done(function (data) {
                    $("#events_list").html(data);
                }).fail(function () {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                }).always(function () {
                    mApp.unblock("#events_list");
                });
            });
        },
        refresh: function () {
            mApp.block("#events_list");

            $.ajax({
                url: offers.buildUrl()
            }).done(function (data) {
                $("#events_list").html(data);
            }).fail(function () {
                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
            }).always(function () {
                mApp.unblock("#events_list");
            });
        },
        init: function () {
            offers.refresh();
            offers.prevandnext();
            offers.actions();
        }
    };

    return {
        init: function () {
            offers.init();
        }
    };
}();

$(function () {
    InitApp.init();
});
var InitApp = function () {
    var forumId = $("#forumId").val();
    var page = {
        init: function () {
            this.topics.init();
        },
        topics: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: `/foro/${forumId}/obtener-topicos`,
                    data: {
                        search: $("#search").val()
                    }
                }).done(function (data) {
                    $("#topicsContainer").html(data);
                }).fail(function () {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                }).always(function () {

                });
            }
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                page.topics.load();
            });
        }
    };

    var modal = {
        init: function () {
            this.create.events();
        },
        create: {
            object: $("#add-form").validate({
                submitHandler: function (formElement, e) {
                    $("#btnSave").addLoader();
                    e.preventDefault();
                    var formData = new FormData($("#add-form").get(0));
                    $.ajax({
                        url: $(formElement).attr("action"),
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false,
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        page.topics.load();
                        modal.create.clear();
                    }).fail(function (error) {
                        toastr.error(error.responseText, _app.constants.toastr.title.error);
                        $("#btnSave").removeLoader();
                    }).always(function () {

                    });
                }
            }),
            clear: function () {
                $("#btnSave").removeLoader();
                modal.create.object.resetForm();
                $(".custom-file-label").text('Añadir un archivo');
            },
            events: function () {
                $("#addModal").on("hidden.bs.modal", function () {
                    modal.create.clear();
                });
            }
        },
    };

    return {
        init: function () {
            page.init();
            search.init();
            modal.init();
        },
        pageReload: function () {
            page.topics.load();
        }
    };
}();

 
$(function () {
    InitApp.init();
})
 
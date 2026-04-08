var InitApp = function () {
    var alert = {
        object: $(".validation-summary-valid li"),
        show: function (message) {
            alert.object.text(message);
            alert.object.css("display", "block");
            $("#Password").val("");
        },
        hide: function () {
            alert.object.text("");
            alert.object.css("display", "none");
        }
    }

    var login = {
        init: function () {
            $("#workplaceloginform").validate({
                rules: {
                    username: {
                        required: !0
                    },
                    password: {
                        required: !0
                    }
                }
            });
        }
    };

    var pageInfo = {
        news: {
            load: function () { 
                $.ajax({
                    url: `/workplace-noticias`,
                    type: "GET",
                    dataType: 'html'
                }).done(function (data) {
                    $("#news_container").html(data);
                    modal.news.init();
                }).fail(function (error) {
                }).always(function () {
                })
            },
            init: function () {
                this.load();
            }
        },
        events: {
            load: function () {
                $.ajax({
                    url: `/workplace-eventos`,
                    type: "GET",
                    dataType: 'html'
                }).done(function (data) {
                    $("#events_container").html(data);                   
                }).fail(function (error) {
                }).always(function () {
                })
            },
            init: function () {
                this.load();
            }
        },
        init: function () {
            this.news.init();
            this.events.init();
        }
    };

    var modal = {
        news: {
            load: function (id) {
                $.ajax({
                    url: `/admin/noticias/obtener/${id}`,
                    type: "GET",
                    dataType: 'html'
                }).done(function (data) {
                    $("#modal_container_info").html(data);                
                }).fail(function (error) {
                }).always(function () {
                })
            },
            show: function () {
                $("#newsModal").modal("toggle");
            },
            events: function () {
                $(".btn-read-more").on("click", function () {
                    var id = $(this).data("id");
                    console.log(`presionaste el botonn readmore ${id}`);
                    modal.news.load(id);
                    modal.news.show();
                });

                $('#newsModal').on('hidden.bs.modal', function () {
                    let modalLoader = "";
                    modalLoader += `<div style="text-align:center;margin-top:20px;margin-bottom:20px">`;
                    modalLoader += `<span class= "glyphicon glyphicon-refresh spinning" ></span > Cargando... `;
                    modalLoader += `</div >`;
                    $("#modal_container_info").html(modalLoader);
                });
            },
            init: function () {
                this.events();
            }
        },
        init: function () {
            this.news.init();
        }
    };

    return {
        init: function () {
            pageInfo.init();
            $.extend($.validator.messages, { required: "Este campo es obligatorio" });
            modal.init();
            login.init();
        }
    }
}();

$(function () {
    InitApp.init()
});

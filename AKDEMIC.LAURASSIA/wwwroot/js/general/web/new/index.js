var InitApp = function () {
    var modal = {
        add: {
            object: $("#addnew").validate({
                submitHandler: function (form, e) {
                    e.preventDefault();
                    loader.add();
                    $.ajax({
                        url: $(form).attr("action"),
                        type: "POST",
                        cache: false,
                        contentType: false,
                        processData: false,
                        data: $(form).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        modal.add.clear();
                    }).fail(function (error) {
                        swal({
                            title: 'Error',
                            text: error.responseText,
                            onfirmButtonColor: '#EF5350',
                            ype: 'error'
                        });
                        $("#addnew .error-form-response").html(error.responseText);
                        loader.remove();
                    }).always(function () {

                    });
                }
            }),
            clear: function () {
                modal.add.object.resetForm();
            },
            show: function () {
                $("#example1").modal();
            }
        }
    };
    var loader = {
        add: function () {
            var loader = document.getElementById("loader");
            loader.style.height = loader.parentNode.getBoundingClientRect().height + "px";
            loader.style.width = loader.parentNode.getBoundingClientRect().width + "px";
            loader.style.marginTop = "-" + loader.parentNode.getBoundingClientRect().height + "px";
            loader.style.display = "block";
        },
        remove: function () {
            var loader = document.getElementById("loader");
            loader.style.display = "none";
        }
    };
    var events = {
        init : function(){
            $("#btn-add").on('click', function () {
                modal.add.show();
            });
        }

    };
    return {
        init: function () {
            events.init();
        }
    }
}();

$(function () {
    InitApp.init();
})
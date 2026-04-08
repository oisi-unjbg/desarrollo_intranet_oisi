var InitApp = function () {

    var information = {
        init: function () {
            information.search();
        },
        show: function (dni) {
            mApp.blockPage();
            //console.log(dni);

            var url = `/resultados-admision/postulante/${dni}`;

            //console.log(url);

            $.ajax({
                url: url.proto().parseURL(),
                type: "GET"
            }).done(function (data) {
                $("#name").html(data.name);
                $("#paternalSurname").html(data.paternalSurname);
                $("#maternalSurname").html(data.maternalSurname);
                $("#score").html(data.score + " <span>pts.</span>");
                $("#meritOrder").html(data.meritOrder);
                $("#condition").html(data.condition);
                $("#informationPortlet").removeClass("m--hide").show();
            }).fail(function (e) {
                swal({
                    title: "Error",
                    text: e.responseText,
                    type: "error",
                    showConfirmButton: false
                });
                $("#informationPortlet").addClass("m--hide");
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

                    $("#informationPortlet").addClass("m--hide");
                    return;
                }

                information.show(dni);
            });
        }
    }


    return {
        init: function () {
            information.init();
        }
    }
}();

jQuery(document).ready(function () {
    InitApp.init();
});

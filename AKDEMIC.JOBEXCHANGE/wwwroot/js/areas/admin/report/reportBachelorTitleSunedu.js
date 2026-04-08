(function () {

    $("a.nav-link").click(function () {
        $("a.nav-link").removeClass("active");
        $(this).addClass("active");
        if (this.innerText === "BACHILLER") {
            $("#bachiller_wrapper").parent().show();
            $("#titulo_wrapper").parent().hide();
        }
        else {
            $("#bachiller_wrapper").parent().hide();
            $("#titulo_wrapper").parent().show();
        }
    });

    const toDataUrl = function (url, callback) {
        let xhr = new XMLHttpRequest();
        xhr.onload = function () {
            let reader = new FileReader();
            reader.onloadend = function () {
                callback(reader.result);
            }
            reader.readAsDataURL(xhr.response);
        };
        xhr.open('GET', url);
        xhr.responseType = 'blob';
        xhr.send();
    };

    let options = {
        "language": {
            "lengthMenu": "Mostrar _MENU_ Entradas",
            "zeroRecords": "No se encontraron registros",
            "info": "Mostrando la página _PAGE_ de _PAGES_",
            "infoEmpty": "No hay registros disponibles",
            "infoFiltered": "(filtrado de _MAX_ registros totales)",
            "search": "Buscar: "
        },
        dom: 'Bfrtip',
        serverSide: false,
        buttons: [
            {
                extend: 'excel',
                title: '',
                messageTop: "\n"
            },
            {
                extend: 'pdf',
                orientation: 'landscape',
                pageSize: 'LEGAL',
                title: 'Reporte de graduados - BACHILLER',
            }
        ]
    };

    toDataUrl(url, function (myBase64) {
        options.buttons[1].customize = function (doc) {
            doc.content.splice(1, 0, {
                margin: [0, 0, 0, 12],
                alignment: 'left',
                image: myBase64,
                width: 200,
                height: 37
            });
        };
        options.buttons[0].title = 'Reporte de graduados - BACHILLER';
        options.buttons[1].title = 'Reporte de graduados - BACHILLER';
        $("#bachiller").DataTable(options);
        options.buttons[0].title = 'Reporte de graduados - TÍTULO';
        options.buttons[1].title = 'Reporte de graduados - TÍTULO';
        $("#titulo").DataTable(options);
    });
})();
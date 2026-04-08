var InitApp = function () {
    var datatable = {
        teachers: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/reportes/docentes/por-edad/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.searchValue = $("#search").val();
                        data.minAge = $("#minAge").val();
                        data.maxAge = $("#maxAge").val();
                    }
                },
                pageLength: 30,
                orderable: [],
                columns: [
                    {
                        title: "Usuario",
                        data: "userName"
                    },
                    {
                        title: "Nombre Completo",
                        data: "fullName"
                    },
                    {
                        title: "Email",
                        data: "email"
                    },
                    {
                        title: "Edad",
                        data: "age"
                    } 
                ],
                dom: 'Bfrtip',
                buttons: [
                    'excel','pdf'
                ]
            },
            reload: function () {
                if (this.object == null) {
                    this.object = $("#data-table").DataTable(this.options);
                } else {
                    this.object.ajax.reload();
                }

            },
        },
    };
    var events = {
        init: function () {
            $("#btn-search").on('click', function () {
                var minAge = parseInt("0");
                var maxAge = parseInt("0");
                if ($("#minAge").val() == "" || $("#minAge").val() == "undefined" ||
                    $("#minAge").val() == "" || $("#minAge").val() == "undefined") {
                    showToastrFail("Debe escribir un valor minimo/maximo, positivo");
                } else
                {
                    minAge = parseInt($("#minAge").val());
                    maxAge = parseInt($("#maxAge").val());
                    if (minAge < 0)
                    {
                        showToastrFail("El valor minimo no puede ser menor a 0");
                        return false;
                    }
                    if (maxAge < 0)
                    {
                        showToastrFail("El valor maximo no puede ser menor a 0");
                        return false;
                    }
                    if (maxAge < minAge) {
                        showToastrFail("La edad máxima no puede ser menor a la edad mínima");
                    } else {
                        datatable.teachers.reload();
                    }  
                }        
            });
        }
    }
    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.teachers.reload();
            });
        }
    };
    return {
        init: function () {
            search.init();
            events.init();
        }
    }
}();

$(function () {
    InitApp.init();
})
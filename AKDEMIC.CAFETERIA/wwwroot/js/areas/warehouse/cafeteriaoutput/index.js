var CafeteriaOutPuts = function () {
    var private = {
        objects: {}
    };  

    var inputs = {
        init: function () {
            $("#search").doneTyping(function () {
                private.objects["tbl-data"].draw();
            });
        }
    };

    var options = {
        columnDefs: [
            { "orderable": false, "targets": [1] }
        ],
        ajax: {
            type: "GET",
            dataType: "JSON",
            url: `/almacen/registro-de-salidas/obtener-semana-activa`.proto().parseURL(),
            data: function (values) {
                values.searchValue = $("#search").val();
            }
        },
        columns: [            
            { title: "Descripción" , data: "description" },
            { title: "Fecha de inicio", data:"formatedDateBegin" },
            { title: "Fecha de finalización", data: "formatedDateEnd" },            
            {
                title: "Opciones",
                data: null,
                render: function (data, type, row, meta) {
                    return `<button data-id="${data.id}"  class="btn btn-sm btn-info details"> <i class="fa fa-eye"></i> </button>`
                }
            }            
        ]
    };
    

    var events = {
        datatable_init: function () {
            private.objects["tbl-data"].on("click", ".details", function () {
                var id = $(this).data('id');
   
                window.location.href = `/almacen/registro-de-salidas/dias-activos/${id}`.proto().parseURL();
    
            });

        }

    };

    var dataTable = {
        init: function () {
            if (private.objects["tbl-data"] != null) {
                private.objects["tbl-data"].ajax.reload();
            } else {
                private.objects["tbl-data"] = $("#tbl-data").DataTable(options);
            }
            events.datatable_init();
        }
    };

    return {
        init: function () {
            dataTable.init();      
            inputs.init(); 
        }
    };
}();

$(function () {
    CafeteriaOutPuts.init();
});
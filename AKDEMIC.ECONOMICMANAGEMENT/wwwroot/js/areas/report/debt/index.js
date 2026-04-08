var InitApp = function () {

    var datatable = {
        report: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/reportes/deudas/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.search = $("#search").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Tipo",
                        data: "type"
                    },
                    {
                        title: "Descripción",
                        data: "description"
                    },
                    {
                        title: "Código usuario",
                        data: "userName"
                    },
                    {
                        title: "Fecha emisión",
                        data: "issueDate"
                    },
                    {
                        title: "Monto total",
                        data: null,
                        className: "text-middle",
                        render: function (data) {
                            return `<span> S/. ${data.totalAmount.toFixed(2)} </span>`;
                        }
                    },
                    {
                        title: "Opciones",
                        data: null,
                        render: function (data) {
                            var template = "";
                                //Detail
                                template += "<button ";
                                template += "class='btn btn-secondary btn-detail ";
                                template += "m-btn btn-sm m-btn--icon' ";
                                template += " data-id='" + data.id + "'>";
                                template += "<span><i class='la la-eye'></i><span>Ver</span></span></a> ";                           
                            return template;
                        }
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    'csv', 'excel', 'pdf'
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
                this.events();
            },
            load: function () {
                this.object.ajax.reload();
            },
            events: function () {
                $("#data-table").on('click', '.btn-detail', function (e) {
                    var id = $(this).data('id');
                    modal.load(id);
                });
            }
        },
        init: function () {
            datatable.report.init();
        }
    };
    var modal = {
        init: function(){
            this.events();
        },
        load: function(id){
            $.ajax({
                url: `/reportes/deudas/${id}/information/get`.proto().parseURL()
            }).done(function (result) {
                $("#description").html(`<b> Descripción: </b>  ${result.description}`);
                $("#totalParent").html(`<b> Monto Total: </b>  S/.${result.totalParent.toFixed(2)}`);

                for (var i = 0; i < result.childPayment.length; i++) {
                    $("#childPayment").append(
                        
                        `<div style="padding:2px 10px">
                            <div style="width: 20%; display: inline-block">${i+1}.</div>
                            <div style="width: 40%; display: inline-block; text-align: center"> ${result.childPayment[i].date} </div>
                            <div style="width: 38%; display: inline-block; text-align: end"> S/.${result.childPayment[i].total.toFixed(2)}  </div>
                        </div>`
                    )
                }
                modal.show();
            }).fail(function (error) {
                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
            });
        },
        show: function () {
            $("#paymentModal").modal("toggle");
        },
        clear: function () {
            $("#totalParent").text("");
            $("#description").text("");
            $("#childPayment").empty();
        },
        events: function () {
            $('#paymentModal').on('hidden.bs.modal', function () {
                modal.clear();
            });
        }
    };
    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.report.load();
            });
        }
    }
    return {
        init: function () {
            datatable.init();
            search.init();
        }
    }
}();

$(function () {
    InitApp.init();
});
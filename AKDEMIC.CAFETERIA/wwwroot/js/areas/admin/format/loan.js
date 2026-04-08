var EquipmentTable = function () {
    var datatable;

    $("#sDateStart").datepicker({
        minDate: moment()
    });

    $("#sDateEnd").datepicker({
        minDate: moment()
    });

    var table = {
        load : function(sd, ed)
        {
            var options = {
                search: {
                    input: $('#search')
                },
                data: {
                    type: 'remote',
                    source: {
                        read: {
                            method: 'GET',
                            url: (`/admin/equipos/format/get?sd=${sd}&ed=${ed}`).proto().parseURL(),
                        },
                    },
                    pageSize: 10,
                    saveState: {
                        cookie: true,
                        webstorage: true
                    }
                },
                columns: [
                    {
                        field: 'equipment',
                        title: 'Equipo',
                        width: 200
                    },
                    {
                        field: 'teacher',
                        title: 'Docente',
                        width: 180
                    },
                    {
                        field: 'loandate',
                        title: 'Fecha',
                        width: 180
                    },
                    {
                        field: 'onloan',
                        title: 'Devuelto',
                        width: 70,
                        template: function (row) {
                            if (row.onloan === "SI") {
                                return '<span style="width: 100px;"><span class="m-badge m-badge--success m-badge--wide">' + row.onloan + '</span></span>'
                            }
                            else {
                                return '<span style="width: 100px;"><span class="m-badge m-badge--danger m-badge--wide">' + row.onloan + '</span></span>'
                            }
                        }
                    }
                ]
            };
            datatable = $(".m-datatable").mDatatable(options)
            $("#btnFormat").show();
        }
    }

    var events = {
        init: function () {
            $("#btnQuery").on("click", function (e) {
                if(datatable != null)
                    datatable.destroy();
                table.load($("#sDateStart").val(), $("#sDateEnd").val());
            });

            $("#btnFormat").on("click", function (e) {
                window.open(`/admin/format/loans/report?sd=${$("#sDateStart").val()}&ed=${$("#sDateEnd").val()}`.proto().parseURL(), "_blank");
            });
        }
    };

    return {
        init: function () {
            events.init();
        },
        submit: {
            begin: function () {
                modal.begin();
            },
            complete: function () {
                modal.complete();
            },
            success: function (e) {
                modal.success(e);
            },
            failure: function (e) {
                modal.failure(e);
            }
        }
    };
}();

$(function () {
    EquipmentTable.init();
});
var InitApp = function () {

    var datatable = {
        object: null,
        options: {
            responsive: true,
            processing: true,
            serverSide: false,
            filter: false,
            lengthChange: false,
            paging: false,
            //pageLength: 50,
            ordering: true,
            orderMulti: false,
            columnDefs: [
                { "orderable": false, "targets": [] }
            ],
            language: {
                "processing": "<div class='overlay custom-loader-background'><i class='fa fa-cog fa-spin custom-loader-color'></i></div>",
                "lengthMenu": "",
                "infoEmpty": "",
                "zeroRecords": "No existen registros",
                "info": "",
                "infoFiltered": "_MAX_ / _TOTAL_",
                "paginate": {
                    "next": ">>",
                    "previous": "<<"
                }
            },
            ajax: {
                url: "/admin/turno-matricula/get".proto().parseURL(),
                type: "GET",
                dataType: "JSON",
                data: function (data) {
                    data.term = $("#term_select").val();
                    data.faculty = $("#faculty_select").val();
                    data.career = $("#career_select").val();
                    data.year = $("#year_select").val();
                }
            },
            columns: [
                {
                    data: "faculty",
                    title: "Facultad"
                },
                {
                    data: "career",
                    title: "Escuela Profesional"
                },
                {
                    data: "students",
                    title: "Estudiantes",
                    className: "text-center",
                    width: "100px"
                },
                {
                    data: null,
                    title: "Inicio de matrícula",
                    orderable: false,
                    render: function (row, type, full, meta) {
                        //return `<div class="form-group m-form__group"> <div class="input-group date"> 
                        //        <input type="text" name="CareerShifts[${meta.row}].StartDateTime" class="form-control m-input bg-white" readonly/> 
                        //            <div class="input-group-append"> <span class="input-group-text"><i class="la la-calendar glyphicon-th"></i></span></div></div></div>`

                        return `<input type="text" name="CareerShifts[${meta.row}].StartDateTime" class="form-control form-control-sm bg-white m-input" readonly/> `
                            + `<input hidden name="CareerShifts[${meta.row}].CareerId" value="${row.id}">`;
                    }
                },
                {
                    data: null,
                    title: "Fin de matrícula",
                    orderable: false,
                    render: function (row, type, full, meta) {


                        return `<input type="text" name="CareerShifts[${meta.row}].EndDateTime" class="form-control form-control-sm bg-white m-input" readonly/> `

                        //return `<div class="form-group m-form__group"> <div class="input-group date"> <input type="text" name="CareerShifts[${meta.row}].EndDateTime" class="form-control m-input bg-white" readonly/> <div class="input-group-append"> <span class="input-group-text"><i class="la la-calendar glyphicon-th"></i></span></div></div></div>`;
                    }
                }
            ]
        },
        init: function () {
            //datatable.object = $(".m-datatable").mDatatable(datatable.options);
            datatable.object = $("#ajax_data").DataTable(datatable.options);

            //datatable.object.on("m-datatable--on-init", function (e) {
            //    datetimepicker.init();
            //    form.init();
            //});

            $('#ajax_data').on('draw.dt', function () {
                datetimepicker.init();
                form.init();
            });
        }
    };

    var datepicker = {
        init: function () {
            $("#ResolutionDate").datepicker({
                endDate: "0d"
            });
        }
    };

    var datetimepicker = {
        init: function () {
            //$("#m_datetimepicker_5").datetimepicker({
            //    format: "dd MM yyyy - HH:ii P",
            //    showMeridian: !0,
            //    todayHighlight: !0,
            //    autoclose: !0,
            //    pickerPosition: "bottom-left"
            //})
            $(".m-input").datetimepicker({
                //autoclose: true,
                //format: "dd/mm/yyyy hh:ii"
                format: "dd/mm/yyyy HH:ii P",
                showMeridian: true,
                //locale: "es",
                locale: moment.locale()
            }).on("dp.change", function (e) {
                //console.log("cambio");
                $(this).valid();
            });
        }
    };

    var form = {
        init: function () {
            $("#shiftForm").validate();
        }
    };

    return {
        init: function () {
            datatable.init();
            datepicker.init();
        }
    };
}();

jQuery(document).ready(function () {
    InitApp.init();
});

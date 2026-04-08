var records = function () {
    var datatable;
    var options = {
        data: {            
            source: {
                read: {
                    method: 'GET',
                    url: `/admin/constancias/getrecords`.proto().parseURL()
                }
            }          
        }, 
        sortable: false,
        //columnDefs: [{"orderable": false,"targets": [] }],
        columns: [
            {
                field: 'name',
                title: 'Descripción',
                width: 300
            },
            {
                field: 'relationship',
                title: '¿Es plantilla?',
                width: 300,
                template: function (row) {
                var tmp = "";
                    tmp += `<input type="checkbox" class="checkBox"  title="Inscritos" `;
                    tmp += `name="${row.name}"`;
                    
                if(row.relationship) {
                    tmp += `checked`;
                }
                    tmp += `/> `;  

                return tmp;
                }
            },
            {
                field: 'detail',
                title: 'Ver',
                width: 300, 
                template: function (row) {
                    var tmp = "";
                    tmp += `<button data-index="${row.index}" class="btn btn-primary btn-sm m-btn m-btn--icon btn-download" title="Inscritos">Ver</button>`;
                    return tmp;
                }
            } 

        ]
    };
     

    var initCheckbox = function () {
        $('.m-datatable').on('m-datatable--on-init', function () { //init or update
            $(".checkBox").bootstrapSwitch({
                size: "small",
                onText: "SI",
                offText: "NO",
                onColor: "success",
                offColor: "danger"
            });
        });
    };

    var select2Degrees = function () {
        $.ajax({
            type: "GET",
            url: `/admin/constancias/getstudents`.proto().parseURL()
        }).done(function (data) {
            $("#Student").select2({
                data: data.students
            }).trigger('change'); 
        });
    };

    var events = function () {
        $(".m-datatable").on("switchChange.bootstrapSwitch",".checkBox", function (event, state) {
            var name = event.currentTarget.name;
            var relationship = state;
            console.log(state);
            $.ajax({
                type: 'POST',
                url: `/admin/constancias/accion-constancia`.proto().parseURL(),
                data: { 'name': name, 'relationship': relationship },
                success: function () {
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                },
                error: function () {
                    toastr.error(_app.constants.toastr.message.error.update, _app.constants.toastr.title.error);
                }
            });
        });
         
        $(".m-datatable").on("click", ".btn-download",  function () {
            var index = $(this).data("index");
            console.log(index); 
            var $btn = $(this);
            
             $("#modal-create #Student").select2();
            $("#modal-create").modal('show');
               

            $("#Record").val(index);  
        });

        $('#modal-create').on('shown.bs.modal', function () {
          $('#Student').trigger('focus')
        })

        $("#modal-student-form").validate({
            submitHandler: function () {
                var studentid = $("#Student").val();
                var index = $("#Record").val();
                $(".ladda-button").addLoader();
                $.fileDownload(`/admin/constancias/template/${index}/${studentid}`.proto().parseURL(), {
                    httpMethod: 'GET', successCallback: function (url) {
                        $(".ladda-button").removeLoader();
                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                    }
                });
            }
        });
    };


    return {
        load: function () {
            datatable = $(".m-datatable").mDatatable(options);
            initCheckbox();   
            events();       
            select2Degrees();
        }
    }
}();

$(function () {
    records.load();
});
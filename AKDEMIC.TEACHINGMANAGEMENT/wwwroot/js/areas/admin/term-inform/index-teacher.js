var solicitude = function () {
    var datatable;

    var rowFiles = {};

    var options = {
        data: {
            type: 'remote',
            source: {
                read: {
                    method: 'GET',
                    url: ('/admin/informes/teacher/get').proto().parseURL(),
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
                field: 'course',
                title: 'Curso',
            },
            {
                field: 'section',
                title: 'Sección',
            },
            {
                field: 'start',
                title: 'Fecha de Inicio',
            },
            {
                field: 'end',
                title: 'Fecha de Fin',
            },
            {
                field: 'term',
                title: 'Periodo Académico',
            },
            {
                field: 'options',
                title: 'Opciones',
                width: 150,
                sortable: false,
                filterable: false,
                template: function (row) {
                    rowFiles[`${row.id}`] = row.files;
                    return '<button data-termInformId="' + row.id + '" class="btn btn-primary btn-sm m-btn m-btn--icon btn-attach" title="Adjuntar"><span><i class="la la-edit"></i><span>Adjuntar</span></span></button>';
                }
            }
        ]
    };



    var events = {
        init: function () {
            datatable.on('click', '.btn-attach', function () {
                $("#detail_modal").modal("show");
                
                var termInformId = $(this).data("terminformid");
                var files = rowFiles[`${termInformId}`];

                if (files !== null) {

                    var newHtml = "";
                    for (var i = 0; i < files.length; i++) {
                        newHtml += `<span class="m-form__help file-downlad-currentdoc">Descargar informe ${i+1}, <a href="${files[i]}">aquí</a></span>`;
                    }
                    $("#file-selector-container").append(newHtml);
                }

                $("#TermInformId").val(termInformId);
            });

            $('#File').on('change', function () {
                let fileName = $(this).val();
                $(this).next().next().html(fileName);
            });           

            $("#detail_modal").on("hidden.bs.modal", function () {
                $("#detail_modal .file-downlad-currentdoc").remove();
            })

           
        }
    };
    
    var validate = {
        init: function () {
            $("#add-form").validate({
                submitHandler: function () {
                    $("#btnSaveSyllabus").addLoader();
                    return true;
                }
            }); 
        }
    }

    return {
        init: function () {
            datatable = $(".m-datatable").mDatatable(options);
            validate.init();
            events.init();
            
        }
    }
}();

$(function () {
    solicitude.init();
});

//https://galactic.ink/sphere/#
var CHARTCOLORS = [
    '#FF0000',
    '#FF4800',
    '#FEFF00',
    '#48FF00',
    '#0098FF',
    '#0019FF',
    '#FFEE00',
    '#86FF00',
    '#00C9FF',
    '#0043FF',
    '#FF0057'
];


(function ($) {

    $.fn.CreateDoughnutChart = function (data, w, h) {
        
        
        var datasets = [];
        $.each(data.Series, function (id, serie) {
           
        
            var x = 0;
            $.each(serie.data, function (id, chart) {
                var data = [];
                var backgroundColor = [];

                $.each(chart, function (id, point) {
                    if (point.Y != null) {
                        data.push(
                            point.Y
                        );
                    } else {
                        data.push(
                            0
                        );
                    }

                    backgroundColor.push(point.Color)
                })

                datasets.push(
                    {
                        data: data,
                        label: "DEmo",
                        backgroundColor: backgroundColor
                    }
                );


            });

           

        });
  
        var config = {
            type: 'doughnut',
            data: {
                datasets: datasets,
                labels:  data.Ticks
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                legend: {
                    position: 'top',
                },
                title: {
                    display: false,
                    text: ''
                },
                animation: {
                    animateScale: true,
                    animateRotate: true
                }
            }
        };

        var id = $(this)[0].id;
        var showTitle = false;
        var ctx = document.getElementById(id).getContext('2d');

        if (data.Title != "") {
            showTitle = true;
        }

        if (h - 100 < 100) {
            h = 100;
        } else {
            h = h - 100;
        }


        if (w - 50 < 50) {
            w = 50;
        } else {
            w = w - 50;
        }



        ctx.canvas.parentNode.style.height = h + 'px';
        ctx.canvas.parentNode.style.width = w + 'px';

        var chart = new Chart(ctx, config);

        $($(this)[0]).show();
        return this;

    }




    //-.......................
    $.fn.CreateLineChart = function (data, w, h) {

        var datasets = [];
        var colorindex = 0;
        $.each(data.Series, function (id, serie) {
            var data = [];
            var x = 0;
            $.each(serie.data, function (id, point) {
                //if (point.X.indexOf("/Date(") >= 0) {
                //    point.X = new Date(parseInt(point.X.substr(6)));
                //}

                if (point.Y != null) {
                    data.push(
                        point.Y
                    );
                } else {
                    data.push(
                        0
                    );
                }
                
                x++;
            })

            var color = serie.color;

            if (color == null || color== undefined) {
                color = CHARTCOLORS[colorindex];
                colorindex++;

                if (colorindex >= CHARTCOLORS.length) {
                    colorindex = 0;
                }
            }

            datasets.push(
                {
                    backgroundColor: color,
                    borderColor: color,
                    data: data,
                    label: serie.Label,
                    type: 'line',
                    pointRadius: 0,
                    fill: false,
                    lineTension: 0,
                    borderWidth: 2
                }
            );
            
        });


    

        var id = $(this)[0].id;
        var showTitle = false;
        var ctx = document.getElementById(id).getContext('2d');

        if (data.Title != "") {
            showTitle = true;
        }

        if (h - 100 < 100) {
            h = 100;
        } else {
            h = h - 100;
        }


        if (w - 50 < 50) {
            w = 50;
        } else {
            w = w - 50;
        }



        ctx.canvas.parentNode.style.height = h + 'px';
        ctx.canvas.parentNode.style.width = w + 'px';


        var config = {
            type: 'line',
            data: {
                labels: data.Ticks,
                datasets: datasets
            },
            options: {
                title: {
                    display: showTitle,
                    text: data.Title
                },
                responsive: true,
                maintainAspectRatio: false,
                tooltips: {
                    mode: 'index',
                    intersect: false,
                },
                hover: {
                    mode: 'nearest',
                    intersect: true
                },
                scales: {
                    xAxes: [{
                        display: true,
                        scaleLabel: {
                            display: false,
                            labelString: '&nbsp;'
                        }
                    }],
                    yAxes: [{
                        display: true,
                        scaleLabel: {
                            display: false,
                            labelString: '&nbsp;'
                        }
                    }]
                }
            }
        };


        var chart = new Chart(ctx, config);

        $($(this)[0]).show();
        return this;
    }


    $.fn.CreateLabels = function (data, w, h) {
        if (data) {

            var w = 12;
            switch (data.Series[0].data.length) {
                case 1:
                    w = 12;
                    break;

                default:
                    w = 6;
                    break;
            }


            var html = "<div class='row'>";
            $.each(data.Series[0].data, function (id, item) {
                html = html + `
                  <div class="col-lg-${w} col-md-${w} col-sm-12">
                    <div class="panel widget bg-${item.Backgroud}">
                        <div class="row row-table">
                            <div class="col-xs-4 text-center bg-${item.Backgroud}-dark pv-lg">
                                <em class="${item.Icon} fa-3x"></em>
                            </div>
                            <div class="col-xs-8 pv-lg">
                                <div class="h1 m0 text-bold">${item.Texto}</div>
                                <div class="text-uppercase">${item.SubTexto}</div>
                            </div>
                        </div>
                    </div>
                </div>
                `;
            });
            html = html + '</div>'
             

            $($(this)[0]).html(html);
    

            $($(this)[0]).show();
        } else {
            $($(this)[0]).html('<span>No hay datos disponibles</span>');
        }

        return this;
    }


    $.fn.CreateKnobs = function (data, w, h) {
        if (data) {

          

            var w = 4;
            switch (data.Series[0].data.length) {
                case 1:
                    w = 12;
                    break;

                case 2:
                    w = 6;
                    break;
            }

            
            var html = "";
            var diferencia = 0;
            var Indicador = "";
            $.each(data.Series[0].data, function (id, item) {
                diferencia = item.Total - item.Actual;

                if (item.Actual > item.Total) {
                    item.Total = item.Actual;
                }  
                

                if (diferencia == 0) {
                    Indicador = "";    
                } else {
                    if (diferencia > 0) {
                        Indicador = "<span class='text-danger'><em class='fa fa-chevron-circle-down'></em>&nbsp" + Math.abs(diferencia) + "</span>";
                    } else {
                        Indicador = "<span class='text-success'><em class='fa fa-chevron-circle-up'></em>&nbsp" + Math.abs(diferencia) + "</span>";
                    }
                }
                
               

                html = html + `
                   <div class='col-lg-${w} col-md-${w} col-sm-12'>
                            <div class='panel'>
                                <div class='panel-heading'>
                                    <div class='row bg-gray-lighter' >
                                        <div class='col-lg-6 col-md-6 col-sm-12'>
                                            ${item.Text}
                                        </div>
                                        <div class='col-lg-6 col-md-6 col-sm-12'>
                                            <div class='pull-right'>
                                            ${Indicador}
                                            </div>
                                        </div>
                                    </div>           
                             </div>
                                <div class='panel-body text-center'>
                                    <input id='knob-item-${item.Id}' type='text' value='${item.Actual}' data-width="80%" data-min='0' data-max='${item.Total}' class='kpiknob'>
                                </div>
                            </div>
                        </div>
                `;
            });

 
            $($(this)[0]).html(html);
            $(".kpiknob").knob({
                readOnly: true
            });

            $($(this)[0]).show();
        } else {
            $($(this)[0]).html('<span>No hay datos disponibles</span>');
        }

        return this;
    }


    $.fn.CreateChartTable = function (data) {
        if (data) {
            var htmltable = "<table class='table table-striped table-bordered table-hover'>";
            var rcontent = "";
            var rows = "";

            $.each(data.Rows, function (i, row) {
                if (row.IsHeader == true) {
                    rcontent = ""
                    $.each(row.Cells, function (i, cell) {
                        rcontent = rcontent + `<th style='text-align:${cell.Align}'>${cell.Content}</th>`;
                    });
                    htmltable = htmltable + `<thead><tr>${rcontent}</tr></thead>`;

                } else {
                    rcontent = ""
                    $.each(row.Cells, function (i, cell) {
                        rcontent = rcontent + `<td style='text-align:${cell.Align}'>${cell.Content}</td>`;
                    });
                    rows = rows + `<tr>${rcontent}</tr>`;

                }
            });

            htmltable = htmltable + `<tbody>${rows}</tbody></table>`;
            $($(this)[0]).html(htmltable);
        } else {
            $($(this)[0]).html('<span>No hay datos disponibles</span>');
        }

        return this;
    }

    $.fn.CreateChartStackedBars = function (data, w, h) {

        if (data.Series) {

            var seriesdata = [];


            $(this).show();



            $.each(data.Series, function (i, serie) {
                var tmp = [];
                $.each(serie.data, function (i, point) {
                    tmp.push(point.Y)
                });
                seriesdata.push({ "label": serie.Label, "data": tmp, "backgroundColor": serie.color });
            });

            var barChartData = {
                "labels": data.Ticks,
                "datasets": seriesdata
            }

            var id = $(this)[0].id;

            var ctx = document.getElementById(id).getContext('2d');

            if (h - 100 < 100) {
                h = 100;
            } else {
                h = h - 100;
            }


            if (w - 50 < 50) {
                w = 50;
            } else {
                w = w - 50;
            }

            ctx.canvas.parentNode.style.height = h + 'px';
            ctx.canvas.parentNode.style.width = w + 'px';

            var chart = new Chart(ctx, {
                type: 'bar',
                data: barChartData,
                options: {
                    maintainAspectRatio: false,
                      title: {
                        display: false,
                    },
                    tooltips: {
                        mode: 'index',
                        intersect: false
                    },
                    responsive: true,
                    scales: {
                        xAxes: [{
                            stacked: true,
                        }],
                        yAxes: [{
                            stacked: true
                        }]
                    }
                }
            });

        }

        return this;
    };

}(jQuery));
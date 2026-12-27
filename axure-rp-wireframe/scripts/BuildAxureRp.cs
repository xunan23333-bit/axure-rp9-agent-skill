using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using System.Globalization;
using System.Web.Script.Serialization;
using Axure.Constants;
using Axure.Document;
using Axure.DocumentAPI;
using Axure.DocumentModel.Objects;
using Axure.DocumentModel.Expressions;
using Axure.DocumentModel.Interaction;
using Axure.Platform;
using Axure.Platform.Drawing;
using Axure.Generators.Generators;
using IScope = Axure.StringFunctionsParser.IScope;
using IVariable = Axure.StringFunctionsParser.IVariable;
using ErrorSTO = Axure.StringFunctionsParser.ErrorSTO;

class BuildAxureRp {
 sealed class QuietExportServices : Axure.Platform.Win32.WxPlatformServices {
  public override void OpenPrototype(string url, Axure.Platform.Browser browser) {
   Console.WriteLine("Skipped automatic browser launch (local HTML export).");
  }
 }
 static string Ax;
 static Dictionary<string,zg> Variables;
 static string DefaultFont;
 static Dictionary<Repeater,int> ColumnCounts;
 static Dictionary<ki,Repeater> RowOwners;
 static mi VariableStore;
 static Dictionary<string,LogicalComparison> Comparisons() { return new Dictionary<string,LogicalComparison> {
  {"eq",LogicalComparison.Equals},{"ne",LogicalComparison.NotEquals},
  {"gt",LogicalComparison.GreaterThan},{"ge",LogicalComparison.GreaterThanEqualTo},
  {"lt",LogicalComparison.LessThan},{"le",LogicalComparison.LessThanEqualTo}
 }; }
 const string Pine="#333333";
 static readonly Dictionary<string,double> Durations=new Dictionary<string,double>();
 static readonly BindingFlags Flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static|BindingFlags.Instance;
 [STAThread] static void Main(string[] args) {
  Ax=Path.GetFullPath(args[0]);
  AppDomain.CurrentDomain.AssemblyResolve += (s,e) => { var p=Path.Combine(Ax,new AssemblyName(e.Name).Name+".dll"); return File.Exists(p) ? Assembly.LoadFrom(p) : null; };
  Environment.SetEnvironmentVariable("PATH",Ax+";"+Environment.GetEnvironmentVariable("PATH"));
  try { Run(args); } catch(Exception e) { for(var ex=e;ex!=null;ex=ex.InnerException) { Console.Error.WriteLine(ex.GetType().Name+" "+ex.Message); try{Console.Error.WriteLine(ex.StackTrace);} catch{} } Environment.ExitCode=1; }
 }
 static void Export(string rp,string target) {
  var doc=RPDocument.Load(rp);
  var file=(ach)typeof(RPDocument).GetFields(Flags).Single(x=>x.FieldType==typeof(ach)).GetValue(doc);
  var root=(x3)Call(file,typeof(ach),"a",typeof(oj),new Type[0]);
  var config=new on(root);
  Call(config,typeof(on),"e",typeof(void),new[]{typeof(string)},target);
  Directory.CreateDirectory(target);
  if(!new HtmlPrototypeGenerator(config).Generate(file)) throw new Exception("Axure HTML export did not finish");
  Console.WriteLine("Exported "+target);
 }
 static object Call(object obj,Type type,string name,Type returns,Type[] parameters,params object[] values) {
  return type.GetMethods(Flags|BindingFlags.DeclaredOnly).Single(m=>m.Name==name && m.ReturnType==returns &&
   m.GetParameters().Select(p=>p.ParameterType).SequenceEqual(parameters)).Invoke(obj,values);
 }
 static Guid Id(ki o) { return (Guid)Call(o,typeof(ki),"a",typeof(Guid),new Type[0]); }
 static ra Owner(ki o) { return (ra)Call(o,typeof(ki),"g",typeof(ra),new Type[0]); }
 static void Style(kr w,PName key,object value) {
  try { Call(w,typeof(kr),"a",typeof(void),new[]{typeof(PName),typeof(object),typeof(bool),typeof(bool)},key,value,false,false); } catch(Exception e) { throw new Exception("Style "+key+" "+value.GetType(),e); }
 }
 static SolidFill Fill(string c) {
  if(c==null) return SolidFill.Transparent;
  var color=System.Drawing.ColorTranslator.FromHtml(c);
  return new SolidFill(AxColor.FromArgb(color.A,color.R,color.G,color.B));
 }
 static void Place(tk d,kr w,string name,int x,int y,int width,int height) {
  w.Name=name; d.DiagramObjects.Add(w); Style(w,PName.LOCATION,new Point(x,y)); Style(w,PName.SIZE,new Size(width,height));
 }
 static VectorShape Box(tk d,string name,int x,int y,int w,int h,string fill=null,int radius=0,string stroke=null,Shape shape=Shape.Rectangle,
  string label="",int font=14,string color=Pine,bool bold=false,bool center=false,string face=null) {
  var b=new VectorShape(Owner(d),shape,label,VectorLegacyType.None,false);
  Place(d,b,name,x,y,w,h);
  Style(b,PName.FILL,Fill(fill)); Style(b,PName.BORDER_FILL,Fill(stroke)); Style(b,PName.BORDER_WIDTH,stroke==null?0.0:1.0);
  if(radius>0) Style(b,PName.CORNER_RADIUS,(double)radius);
  Style(b,PName.FONT_NAME,face??DefaultFont); Style(b,PName.FONT_SIZE,font*0.75); Style(b,PName.FONT_WEIGHT,bold?700:400);
  Style(b,PName.FORE_GROUND_FILL,Fill(color)); Style(b,PName.VERTICAL_ALIGNMENT,AxStringAlignment.Center);
  Style(b,PName.HORIZONTAL_ALIGNMENT,center?AxStringAlignment.Center:AxStringAlignment.Near);
  foreach(var side in new[]{PName.PADDING_LEFT,PName.PADDING_TOP,PName.PADDING_RIGHT,PName.PADDING_BOTTOM}) Style(b,side,0.0);
  return b;
 }
 static DynamicPanel Panel(tk d,DynamicPanel panel,string name,int x,int y,int w,int h) {
  if(panel==null) panel=new DynamicPanel(Owner(d));
  Place(d,panel,name,x,y,w,h); panel.FitToContent=false; Style(panel,PName.SIZE,new Size(w,h));
  return panel;
 }
 static yf[] States(DynamicPanel panel,params string[] names) {
  if(panel.NumberOfPanelStates>names.Length) panel.RemovePanelStates(panel.PanelStates.Skip(names.Length).ToArray());
  while(panel.NumberOfPanelStates<names.Length) panel.AddPanelState(new ty(Owner(panel).j(),Owner(panel).h(),Owner(panel).kx(),Owner(panel).mi()));
  var all=panel.PanelDiagrams.ToArray();
  for(int i=0;i<names.Length;i++) { all[i].Name=names[i]; all[i].DiagramObjects.Clear(); }
  return all;
 }
 static ael InteractionMap(g4 widget) {
  var w=widget as kr;
  return w!=null?w.IxMap:((ok)widget).IxMap;
 }
 static void SetCases(g4 widget,IxEventType kind,params IxCase[] cases) {
  var map=InteractionMap(widget);
  var en=(o0)Call(map,typeof(ael),"b",typeof(o0),new[]{typeof(IxEventType)},kind);
  for(int i=0;i<cases.Length;i++) {
   cases[i].IxMap=map;
   var node=Insert(map,en,i,cases[i]);
   IxAction[] actions=Actions[cases[i]];
   for(int j=0;j<actions.Length;j++) Insert(map,node,j,actions[j]);
  }
  widget.UpdateIxMap();
 }
 static o0 Insert(cb map,o0 parent,int index,object item) {
  return (o0)Call(map,typeof(cb),"a",typeof(o0),new[]{typeof(o0),typeof(o0),typeof(int),typeof(object)},null,parent,index,item);
 }
 static Dictionary<IxCase,IxAction[]> Actions;
 static IxCase Case(ki widget,string description,Expr condition,bool newIf,params IxAction[] actions) {
  var c=new IxCase(Owner(widget)){ Description=description, Condition=condition, IsNewIfGroup=newIf, IsEnabled=true };
  Actions.Add(c,actions); return c;
 }
 static aan PathFor(ra o,kr target) {
  return new aan(o,new List<Guid>(),new List<Guid>(),Id(target));
 }
 static IxAction State(ki source,DynamicPanel panel,SetStateType type,int repeatMs=0,yf specific=null,bool loop=true,bool skipFirst=true,ActionSpec effect=null) {
  var owner=Owner(source);
  var action=new IxSetPanelStateAction(owner,Durations);
  var path=PathFor(owner,panel);
  action.AddPath(path);
  if(specific!=null) action.SetPanelPathToDiagramAssociation(path,(Guid)Call(specific.State,typeof(ra),"i",typeof(Guid),new Type[0]));
  else action.SetPanelPathToStateType(path,type);
  if(effect!=null && effect.transition!=null) {
   var mode=(FadeEasingType)Enum.Parse(typeof(FadeEasingType),effect.transition);
   action.SetEnterEasing(path,mode);
   action.SetExitEasing(path,mode);
   action.SetEnterDuration(path,effect.durationMs);
   action.SetExitDuration(path,effect.durationMs);
   action.SetEnterAnimation(path,AnimationEasing.Swing);
   action.SetExitAnimation(path,AnimationEasing.Swing);
  }
  if(type==SetStateType.Next || type==SetStateType.Previous) action.SetLoop(path,loop);
  if(repeatMs>0) { action.SetRepeat(path,true); action.SetRepeatInterval(path,repeatMs); action.SetRepeatSkipFirst(path,skipFirst); }
  return action;
 }
 static IxAction Go(ki source,yo target) {
  var owner=Owner(source);
  return new IxLinkWindowAction(owner) {Target=new IxTarget(owner){TargetPagePackageId=(Guid)Call(target,typeof(ra),"i",typeof(Guid),new Type[0])}};
 }
 static IxAction Move(ki source,DynamicPanel panel,MoveBehavior behavior,int x=0,int y=0,bool animate=false,int? minX=null,int? maxX=null,int? minY=null,int? maxY=null,StringLiteral positionY=null,StringLiteral positionX=null) {
  var owner=Owner(source);
  var action=new IxMoveWidgetAction(owner,Durations){IxMap=((kr)source).IxMap};
  var path=PathFor(owner,panel);
  action.AddPath(path);
  action.SetMoveType(path,behavior);
  if(minX.HasValue || maxX.HasValue || minY.HasValue || maxY.HasValue) {
   var both=behavior==MoveBehavior.Drag;
   Require((both || behavior==MoveBehavior.DragX) && minX.HasValue && maxX.HasValue && minX<=maxX
    && (both ? minY.HasValue && maxY.HasValue && minY<=maxY : !minY.HasValue && !maxY.HasValue),
     "Supply ordered axis bounds for a drag movement.");
   Func<string,string,LogicalComparison,int,Expr> bound=(edge,delta,op,limit)=>new BinaryExpr(owner,op,
     new BoundaryDirectionLiteral(edge,new StringLiteral(owner,"[[Target."+edge+"+"+delta+"]]",new fq(),null,null)),
     new StringLiteral(owner,limit.ToString(CultureInfo.InvariantCulture),new fq(),null,null));
   Expr limits=new BinaryExpr(owner,LogicalComparison.And,
     bound("left","DragX",LogicalComparison.GreaterThanEqualTo,minX.Value),
     bound("left","DragX",LogicalComparison.LessThanEqualTo,maxX.Value));
   if(both) limits=new BinaryExpr(owner,LogicalComparison.And,limits,new BinaryExpr(owner,LogicalComparison.And,
     bound("top","DragY",LogicalComparison.GreaterThanEqualTo,minY.Value),
     bound("top","DragY",LogicalComparison.LessThanEqualTo,maxY.Value)));
   action.SetBoundaryCondition(path,limits);
  }
  if(behavior==MoveBehavior.Location) {
   if(positionX==null) action.SetXValue(path,x.ToString(CultureInfo.InvariantCulture),new fq());
   else action.SetXValue(path,positionX.RawValue,positionX.Scope);
   if(positionY==null) action.SetYValue(path,y.ToString(CultureInfo.InvariantCulture),new fq());
   else action.SetYValue(path,positionY.RawValue,positionY.Scope);
   if(animate) { action.SetDuration(path,160); action.SetEasing(path,AnimationEasing.Swing); }
  }
  return action;
 }

 static void Run(string[] args) {
  // Initialize Axure-dependent types after Main installs the assembly resolver.
  ColumnCounts=new Dictionary<Repeater,int>();
  RowOwners=new Dictionary<ki,Repeater>();
  Actions=new Dictionary<IxCase,IxAction[]>();
  System.Windows.Forms.Application.EnableVisualStyles();
  Axure.Platform.Win32.Direct2d.Dx.Init();
  AxPlatform.RegisterPlatformInformation(new Axure.Platform.Win32.W32PlatformInformation());
  AxPlatform.RegisterPlatformServiceProvider(new QuietExportServices());
  var app=AxPlatform.ApplicationFiles;
  app.GetType().GetProperty("StartupPath").GetSetMethod(true).Invoke(app,new object[]{Ax});
  app.Initialize();
  lk.a(new abf());

  var serializer=new JavaScriptSerializer { MaxJsonLength=Int32.MaxValue, RecursionLimit=128 };
  string json=File.ReadAllText(args[1]);
  CheckFields(serializer.DeserializeObject(json),typeof(ProjectSpec),"$");
  var spec=serializer.Deserialize<ProjectSpec>(json);
  DefaultFont=String.IsNullOrWhiteSpace(spec.fontName)?"Microsoft YaHei":spec.fontName;
  Require(spec!=null && spec.pages!=null && spec.pages.Count>0,"Provide at least one page.");
  if(args.Length>3 && args[3]=="--probe") { Probe(spec,args[2]); return; }
  var file=new ach();
  oj.a(file,(xt)1,spec.title??"Prototype");
  var root=(oj)Call(file,typeof(ach),"a",typeof(oj),new Type[0]);
  VariableStore=(mi)typeof(x3).GetFields(Flags).Single(f=>f.FieldType==typeof(mi)).GetValue(root);
  Variables=new Dictionary<string,zg>(StringComparer.OrdinalIgnoreCase);
  foreach(var variable in spec.variables??new List<VariableSpec>()) {
   Require(variable!=null && ValidIdentifier(variable.name),"Invalid global variable name.");
   Require(VariableStore.GetVarByName(variable.name)==null,"Duplicate or reserved variable: "+variable.name);
   Variables.Add(variable.name,VariableStore.a(variable.name,variable.value??""));
  }
  var sitemap=new pg(root);
  root.a(sitemap);
  var tree=(r3)Call(sitemap,typeof(cb),"a",typeof(r3),new Type[0]);
  var pages=new Dictionary<string,yo>(StringComparer.Ordinal);
  var pageNames=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
  var pageNodes=new Dictionary<string,o0>(StringComparer.Ordinal);
  var siblingCounts=new Dictionary<o0,int>();
  foreach(var p in spec.pages) {
   Require(!String.IsNullOrWhiteSpace(p.id) && !String.IsNullOrWhiteSpace(p.name),"Page id/name missing.");
   Require(pageNames.Add(p.name),"Duplicate page name: "+p.name);
   var page=new yo(root,null);
   var id=PackageId(page);
   Require(id!=Guid.Empty,"Missing native page ID.");
   root.a(id,"Axure:Page",p.name);
   o0 parent=tree;
   if(p.parent!=null) Require(pageNodes.TryGetValue(p.parent,out parent),"Parent page must appear earlier: "+p.parent);
   int count;
   siblingCounts.TryGetValue(parent,out count);
   var node=Insert(sitemap,parent,count,id);
   siblingCounts[parent]=count+1;
   sitemap.c1(node,p.name);
   pageNodes.Add(p.id,node);
   pages.Add(p.id,page);
  }
  var path=Path.GetDirectoryName(Path.GetFullPath(args[1]));
  foreach(var p in spec.pages) {
   var page=pages[p.id];
   var widgets=new Dictionary<string,kr>(StringComparer.Ordinal);
   var states=new Dictionary<DynamicPanel,Dictionary<string,yf>>();
   var eventSources=new List<Tuple<g4,List<EventSpec>>>();
   if(p.width>0 && p.height>0)
    Box(page.Diagram,"Background",0,0,p.width,p.height,p.background??"#FFFFFF");
   AddWidgets(page.Diagram,p.widgets,path,widgets,states,eventSources);
   eventSources.Add(Tuple.Create((g4)page,p.events));
   foreach(var source in eventSources)
    Bind(source.Item1,source.Item2,widgets,states,pages);
   foreach(var panel in states)
    foreach(var state in panel.Key.PanelStates) Store(file,state);
   Store(file,page);
  }
  Store(file,root);
  var document=RPDocument.Load(file);
  var temporary=Path.Combine(Path.GetDirectoryName(args[2]),Guid.NewGuid().ToString("N")+".rp");
  try {
   RPDocument.Save(document,temporary);
   var reopened=RPDocument.Load(temporary);
   var reopenedPages=new Dictionary<string,RPDiagramPackage>(StringComparer.Ordinal);
   CheckTree(reopened,reopened.Sitemap.RootNodes,null,spec.pages,reopenedPages);
   Require(reopenedPages.Count==spec.pages.Count,"Page count changed after reopening.");
   foreach(var p in spec.pages) CheckSaved(reopenedPages[p.id].Diagram.Widgets,p.widgets);
   if(args.Length>3 && !String.IsNullOrWhiteSpace(args[3])) Export(temporary,args[3]);
   File.Move(temporary,args[2]);
  } finally { if(File.Exists(temporary)) File.Delete(temporary); }
  Console.WriteLine("Saved "+args[2]);
 }
 static void CheckFields(object value,Type type,string path) {
  type=Nullable.GetUnderlyingType(type)??type;
  if(value==null) return;
  if(type.IsGenericType && type.GetGenericTypeDefinition()==typeof(List<>)) {
   var list=value as System.Collections.IList;
   Require(list!=null,"Expected an array at "+path);
   for(int i=0;i<list.Count;i++) CheckFields(list[i],type.GetGenericArguments()[0],path+"["+i+"]");
   return;
  }
  if(type==typeof(string) || type==typeof(int) || type==typeof(bool)) {
   Require(type.IsInstanceOfType(value),"Expected "+type.Name+" at "+path);
   return;
  }
  var fields=value as Dictionary<string,object>;
  Require(fields!=null,"Expected an object at "+path);
  foreach(var field in fields) {
   var member=type.GetProperty(field.Key);
   Require(member!=null,"Unknown field "+path+"."+field.Key);
   CheckFields(field.Value,member.PropertyType,path+"."+field.Key);
  }
 }
 static T Lookup<T>(Dictionary<string,T> values,string id,string category) {
  T found;
  if(id==null || !values.TryGetValue(id,out found)) throw new InvalidDataException("Unknown "+category+": "+id);
  return found;
 }
 static Guid PackageId(ra model) {
  return (Guid)Call(model,typeof(ra),"i",typeof(Guid),new Type[0]);
 }
 static void Store(ach file,ra model) {
  Call(file,typeof(ach),"a",typeof(void),new[]{typeof(ra),typeof(Stream)},model,null);
 }
 static void Require(bool condition,string problem) {
  if(!condition) throw new InvalidDataException(problem);
 }
 static void CheckTree(RPDocument document,IEnumerable<RPTreeMapNode> nodes,string parent,
  List<PageSpec> pages,Dictionary<string,RPDiagramPackage> result) {
  var found=nodes.ToArray();
  var expected=pages.Where(p=>p.parent==parent).ToArray();
  Require(found.Length==expected.Length,"Page tree differs after reopening.");
  for(int i=0;i<found.Length;i++) {
   var actual=(RPDiagramPackage)document.LoadPackage((RPPackageHandle)found[i].NodeValue);
   Require(actual!=null && actual.PackageName==expected[i].name,"Cannot reopen page "+expected[i].name);
   result.Add(expected[i].id,actual);
   CheckTree(document,found[i].ChildNodes,expected[i].id,pages,result);
  }
 }
 static IEnumerable<Axure.DocumentAPI.Widgets.RPShape> Labels(IEnumerable<RPWidget> ws) {
  foreach(var w in ws) {
   if(ModelWidget(w) is Layer) foreach(var child in Labels(w.Widgets)) yield return child;
   var s=w as Axure.DocumentAPI.Widgets.RPShape;
   if(s!=null && !String.IsNullOrWhiteSpace(s.Text)) yield return s;
   var panel=w as Axure.DocumentAPI.Widgets.RPDynamicPanel;
   if(panel!=null) foreach(var state in panel.PanelStates)
    foreach(var child in Labels(state.Widgets)) yield return child;
  }
 }
 static void Probe(ProjectSpec spec,string path) {
  var src=RPDocument.Load(path);
  var pages=new Dictionary<string,RPDiagramPackage>(StringComparer.Ordinal);
  CheckTree(src,src.Sitemap.RootNodes,null,spec.pages,pages);
  var key="edit_"+Guid.NewGuid().ToString("N").Substring(0,8);
  var changed=new List<string>();
  int editedTables=0;
  foreach(var p in spec.pages) {
   var ws=pages[p.id].Diagram.Widgets;
   CheckSaved(ws,p.widgets);
   bool dataChanged=false;
   foreach(var table in p.widgets.Where(w=>w.type=="repeater" && w.rows.Count>0)) {
    var target=ws.SingleOrDefault(w=>w.Name==table.name);
    if(target==null)continue;
    var model=(Repeater)ModelWidget(target);
    var value=key+"Data"+editedTables;
    model.Data.a(0,0,new gd(value),false,false);
    table.rows[0][0]=value;
    dataChanged=true;
    editedTables++;
   }
   var label=Labels(ws).FirstOrDefault();
   if(label==null && !dataChanged) continue;
   if(label!=null)label.Text=key+p.id;
   typeof(RPDiagramPackage).GetMethod("Save",Flags).Invoke(pages[p.id],null);
   if(label==null)continue;
   changed.Add(p.id);
   Console.WriteLine("Probe "+p.id+" "+label.Name);
  }
  Require(changed.Count>0 || editedTables>0,"No editable shape text or eligible data found.");
  var file=Path.Combine(Environment.CurrentDirectory,Guid.NewGuid().ToString("N")+".rp");
  RPDocument.Save(src,file);
  var copy=RPDocument.Load(file);
  pages.Clear();
  CheckTree(copy,copy.Sitemap.RootNodes,null,spec.pages,pages);
  foreach(var p in spec.pages)CheckSaved(pages[p.id].Diagram.Widgets,p.widgets);
  if(editedTables>0)Console.WriteLine("Edited and reopened first cell of "+editedTables+" top-level repeaters.");
  foreach(var id in changed)
   Require(Labels(pages[id].Diagram.Widgets).Any(s=>s.Text==key+id),"Text did not persist: "+id);
  Console.WriteLine("Edited, saved and reopened shape text on "+changed.Count+" of "+spec.pages.Count+" pages.");
 }
 static kr ModelWidget(RPWidget w) {
  return (kr)typeof(RPWidget).GetProperty("DiagramObject",Flags).GetValue(w,null);
 }
 static void CheckSaved(IEnumerable<RPWidget> visible,List<WidgetSpec> specification) {
  var entries=visible.ToList();
  var members=entries.Where(w=>ModelWidget(w) is Layer).SelectMany(w=>w.Widgets).ToList();
  foreach(var wanted in specification??new List<WidgetSpec>()) {
   var widget=entries.SingleOrDefault(item=>item.Name==wanted.name)??members.SingleOrDefault(item=>item.Name==wanted.name);
   Require(widget!=null,"Missing saved widget: "+wanted.name);
   if(wanted.groupName!=null) {
    var parent=ModelWidget(widget).ParentLayer;
    Require(parent!=null && parent.Name==wanted.groupName,"Group did not persist: "+wanted.name);
   }
   if(wanted.type=="repeater") {
    var repeater=(Axure.DocumentAPI.Widgets.RPRepeater)widget;
    CheckSaved(repeater.BaseDiagram.Widgets,wanted.widgets);
    CheckSavedRepeater(repeater,wanted);
   }
   if(wanted.type!="panel") continue;
   var panel=(Axure.DocumentAPI.Widgets.RPDynamicPanel)widget;
   var loaded=panel.PanelStates.ToArray();
   Require(loaded.Length==wanted.states.Count,"Missing saved states: "+wanted.name);
   for(int i=0;i<loaded.Length;i++) {
    Require(loaded[i].DiagramName==wanted.states[i].name,"Missing saved state name: "+wanted.states[i].name);
    CheckSaved(loaded[i].Widgets,wanted.states[i].widgets);
   }
  }
 }
 static void CheckSavedRepeater(Axure.DocumentAPI.Widgets.RPRepeater widget,WidgetSpec spec) {
  var repeater=(Repeater)typeof(RPWidget).GetProperty("DiagramObject",Flags).GetValue(widget,null);
  var data=repeater.Data;
  var columns=(IEnumerable<string>)Call(data,typeof(j3),"d",typeof(IEnumerable<string>),Type.EmptyTypes);
  Require(columns.SequenceEqual(spec.columns),"Repeater columns changed after reopening: "+spec.id);
  Require((int)Call(data,typeof(j3),"a",typeof(int),Type.EmptyTypes)==spec.rows.Count,
   "Repeater row count changed after reopening: "+spec.id);
  var readCell=typeof(j3).GetMethods(Flags).Single(m=>m.Name=="a" && m.ReturnType==typeof(gd)
   && m.GetParameters().Select(p=>p.ParameterType).SequenceEqual(new[]{typeof(int),typeof(int)}));
  var readText=typeof(gd).GetMethods(Flags).Single(m=>m.Name=="a" && m.ReturnType==typeof(string) && m.GetParameters().Length==0);
  for(int row=0;row<spec.rows.Count;row++) {
   for(int column=0;column<spec.columns.Count;column++) {
    var cell=readCell.Invoke(data,new object[]{row,column});
    Require((string)readText.Invoke(cell,null)==spec.rows[row][column],
     "Repeater cell changed after reopening: "+spec.id+" row "+(row+1)+" column "+spec.columns[column]);
   }
  }
  Require(repeater.ItemsPerPage==(spec.itemsPerPage==0?-1:spec.itemsPerPage) && repeater.VerticalSpacing==spec.rowGap,
   "Repeater layout changed after reopening: "+spec.id);
 }
 static Repeater BuildRepeater(tk diagram,WidgetSpec spec,string assets,Dictionary<string,kr> widgets,List<Tuple<g4,List<EventSpec>>> events) {
  var reserved=new HashSet<string>(new[]{"index","isFirst","isLast","isEven","isOdd"},StringComparer.OrdinalIgnoreCase);
  Require(spec.columns!=null && spec.columns.Count>0 && spec.columns.All(ValidIdentifier) &&
   spec.columns.Distinct(StringComparer.OrdinalIgnoreCase).Count()==spec.columns.Count &&
   !spec.columns.Any(reserved.Contains),"Repeater needs unique, non-reserved column identifiers: "+spec.id);
  Require(spec.rows!=null && spec.rows.All(row=>row!=null && row.Count==spec.columns.Count &&
   row.All(value=>value!=null)),"Each repeater row needs one string per column: "+spec.id);
  Require(spec.itemsPerPage>=0 && spec.rowGap>=0,"Repeater itemsPerPage and rowGap must be nonnegative: "+spec.id);
  Require(spec.widgets!=null && spec.widgets.Count>0,"Repeater needs a row template: "+spec.id);
  foreach(var item in spec.widgets) {
   Require(item!=null && (item.type=="text" || item.type=="shape" || item.type=="image" || item.type=="checkbox"),
    "Repeater template supports text, shape, image and checkbox: "+spec.id);
   Require(item.name!="Repeater row bounds","Reserved repeater template widget name: "+item.name);
   Require(item.x>=0 && item.y>=0 && (long)item.x+item.width<=spec.width && (long)item.y+item.height<=spec.height,
    "Repeater template widget lies outside its row: "+item.id);
   Require(item.column==null || ((item.type=="text" || item.type=="shape") && spec.columns.Contains(item.column)),
    "Repeater column binding requires a text or shape and a declared column: "+item.id);
  }
  var repeater=new Repeater(Owner(diagram));
  Place(diagram,repeater,spec.name,spec.x,spec.y,spec.width,spec.height);
  repeater.FitToContent=true;
  var data=repeater.Data;
  // A new RP9 dataset starts with one column and zero rows.
  data.b(0,false);
  for(int column=0;column<spec.columns.Count;column++) {
   data.c(column,false);
   data.a(column,spec.columns[column],false);
  }
  for(int row=0;row<spec.rows.Count;row++) {
   data.a(row,false);
   for(int column=0;column<spec.columns.Count;column++)
    data.a(row,column,new gd(spec.rows[row][column]),false,false);
  }
  ColumnCounts.Add(repeater,spec.columns.Count);
  // Static templates keep their private IDs for compatibility with earlier files.
  bool customItem=spec.events!=null && spec.events.Any(e=>e.eventType=="item");
  Require(!customItem || !spec.widgets.Any(w=>w.column!=null),"Use either item actions or column bindings: "+spec.id);
  bool interactive=customItem || spec.widgets.Any(item=>item.events!=null && item.events.Count>0);
  var rowWidgets=interactive?widgets:new Dictionary<string,kr>(StringComparer.Ordinal);
  Box(repeater.BaseDiagram,"Repeater row bounds",0,0,spec.width,spec.height);
  AddWidgets(repeater.BaseDiagram,spec.widgets,assets,rowWidgets,new Dictionary<DynamicPanel,Dictionary<string,yf>>(),
   events);
  foreach(var item in spec.widgets) RowOwners.Add((ki)rowWidgets[item.id],repeater);
  repeater.SetRepeaterStyle(new List<hw>{
   hw.a(PName.VERTICAL_SPACING,(double)spec.rowGap,null),
   hw.a(PName.ITEMS_PER_PAGE,spec.itemsPerPage==0?-1:spec.itemsPerPage,null)
  });
  var actions=spec.widgets.Where(item=>item.column!=null).Select(item=>
   TextOrVariable(repeater,new ActionSpec{type="setText",target=item.id,value="[[Item."+item.column+"]]"},rowWidgets)).ToArray();
  if(actions.Length>0) SetCases(repeater,IxEventType.OnItemLoad,Case(repeater,"Set row labels",null,true,actions));
  return repeater;
 }
 static void AddWidgets(tk diagram,List<WidgetSpec> specs,string assets,Dictionary<string,kr> widgets,
  Dictionary<DynamicPanel,Dictionary<string,yf>> states,List<Tuple<g4,List<EventSpec>>> events) {
  var names=new HashSet<string>(StringComparer.Ordinal);
  var completed=new HashSet<string>();
  var members=new List<kr>();
  string group=null;
  Action finish=()=>{
   if(group==null)return;
   Require(members.Count>=2 && completed.Add(group) && names.Add(group),"Invalid, duplicate or noncontiguous group: "+group);
   var layer=new Layer(Owner(diagram));
   layer.Name=group;
   diagram.DiagramObjects.Add(layer);
   layer.Add(members.ToArray());
   members.Clear();
  };
  foreach(var w in specs??new List<WidgetSpec>()) {
   if(w.groupName!=group) { finish(); group=w.groupName; }
   if(group!=null)Require(!String.IsNullOrWhiteSpace(group) && !(diagram is x1),"Invalid group.");
   Require(w!=null && !String.IsNullOrWhiteSpace(w.id) && !String.IsNullOrWhiteSpace(w.name)
    && w.width>0 && w.height>0,"Each widget needs id, name, positive width and height.");
   Require(names.Add(w.name),"Duplicate widget name in a diagram: "+w.name);
   Require(w.column==null || diagram is x1,"A column binding requires a repeater row: "+w.id);
   Require(!w.scrollY || w.type=="panel","scrollY requires a panel: "+w.id);
   Require(w.type=="repeater" || (w.columns==null && w.rows==null && w.widgets==null && w.rowGap==0 && w.itemsPerPage==0),
    "Repeater fields require a repeater widget: "+w.id);
   kr widget;
   switch(w.type) {
    case "shape":
    case "text":
     Shape shape=Shape.Rectangle;
     if(w.shape!=null) {
      Require(Enum.TryParse<Shape>(w.shape,true,out shape) && Enum.IsDefined(typeof(Shape),shape),"Unknown shape: "+w.shape);
     }
     widget=Box(diagram,w.name,w.x,w.y,w.width,w.height,w.fill,w.radius,w.stroke,shape,
      w.text??w.column??"",w.fontSize>0?w.fontSize:14,w.color??Pine,w.bold,w.center,w.fontName);
     break;
    case "input":
    case "textarea":
     PlainTextObject field=w.type=="input"?(PlainTextObject)new TextBox(Owner(diagram)):new TextArea(Owner(diagram));
     Place(diagram,field,w.name,w.x,w.y,w.width,w.height);
     field.Text=w.text??"";
     field.ReadOnly=w.readOnly;
     if(w.inputType!=null) {
      InputType inputType;
      Require(field is TextBox && Enum.TryParse<InputType>(w.inputType,false,out inputType)
       && Enum.IsDefined(typeof(InputType),w.inputType),"Invalid inputType: "+w.inputType);
      field.Type=(InputType)Enum.Parse(typeof(InputType),w.inputType);
     }
     if(w.color!=null) Style(field,PName.FORE_GROUND_FILL,Fill(w.color));
     if(w.fontName!=null) Style(field,PName.FONT_NAME,w.fontName);
     if(w.alignment!=null) {
      Require(w.alignment=="left" || w.alignment=="center","Input alignment must be left or center.");
      Style(field,PName.HORIZONTAL_ALIGNMENT,w.alignment=="center"?AxStringAlignment.Center:AxStringAlignment.Near);
     }
     if(w.paddingX>0) {
      Style(field,PName.PADDING_LEFT,(double)w.paddingX);
      Style(field,PName.PADDING_RIGHT,(double)w.paddingX);
     }
     if(w.radius>0) Style(field,PName.CORNER_RADIUS,(double)w.radius);
     if(w.bold) Style(field,PName.FONT_WEIGHT,700);
     field.PlaceholderText=w.placeholder??"";
     field.HideHintOnFocus=!field.ReadOnly;
     if(w.fill!=null) Style(field,PName.FILL,Fill(w.fill));
     if(w.stroke!=null) Style(field,PName.BORDER_FILL,Fill(w.stroke));
     if(w.fontSize>0) Style(field,PName.FONT_SIZE,w.fontSize*0.75);
     widget=field;
     break;
    case "droplist":
    case "listbox":
     Require(w.options!=null && w.options.Count>0 && w.selectedIndex>=0 && w.selectedIndex<w.options.Count,
      "List widget requires options and a valid selectedIndex: "+w.id);
     ListObject list=w.type=="droplist"?(ListObject)new ComboBox(Owner(diagram)):new ListBox(Owner(diagram));
     Place(diagram,list,w.name,w.x,w.y,w.width,w.height);
     list.Options=w.options.Select((value,i)=>new ab5(Owner(diagram),value,i==w.selectedIndex)).ToList();

     if(w.color!=null) Style(list,PName.FORE_GROUND_FILL,Fill(w.color));
     if(w.fontName!=null) Style(list,PName.FONT_NAME,w.fontName);
     if(w.radius>0) Style(list,PName.CORNER_RADIUS,(double)w.radius);
     if(w.fill!=null) Style(list,PName.FILL,Fill(w.fill));
     if(w.stroke!=null) Style(list,PName.BORDER_FILL,Fill(w.stroke));
     if(w.fontSize>0) Style(list,PName.FONT_SIZE,w.fontSize*0.75);
     widget=list;
     break;
    case "checkbox":
    case "radio":
     SelectionButton option=w.type=="checkbox"?(SelectionButton)new Checkbox(Owner(diagram)):new RadioButton(Owner(diagram));
     Place(diagram,option,w.name,w.x,w.y,w.width,w.height);
     option.Text=w.text??"";
     option.Selected=w.selected;
     if(option is RadioButton) ((RadioButton)option).RadioGroup=w.radioGroup??"";
     widget=option;
     break;
    case "image":
     Require(!String.IsNullOrWhiteSpace(w.src),"Image src required: "+w.id);
     var source=Path.GetFullPath(Path.Combine(assets,w.src));
     var image=new ImageBox(Owner(diagram));
     Place(diagram,image,w.name,w.x,w.y,w.width,w.height);
     image.Image=new adc(new MemoryStream(File.ReadAllBytes(source)),Path.GetFileName(source));
     image.FitToImage=false;
     Style(image,PName.SIZE,new Size(w.width,w.height));
     if(w.radius>0) Style(image,PName.CORNER_RADIUS,(double)w.radius);
     widget=image;
     break;
    case "panel":
     Require(w.states!=null && w.states.Count>0,"Panel requires states: "+w.id);
     Require(w.states.All(s=>!String.IsNullOrWhiteSpace(s.id) && !String.IsNullOrWhiteSpace(s.name)) &&
      w.states.Select(s=>s.name).Distinct().Count()==w.states.Count,"Each panel state needs id and unique name: "+w.id);
     var panel=Panel(diagram,null,w.name,w.x,w.y,w.width,w.height);
     if(w.scrollY) panel.Scrollbars=PanelScrollbars.VerticalAsNeeded;
     var diagrams=States(panel,w.states.Select(s=>s.name).ToArray());
     states.Add(panel,new Dictionary<string,yf>());
     for(int i=0;i<diagrams.Length;i++) {
      states[panel].Add(w.states[i].id,diagrams[i]);
      AddWidgets(diagrams[i],w.states[i].widgets,assets,widgets,states,events);
     }
     widget=panel;
     break;
    case "repeater":
     widget=BuildRepeater(diagram,w,assets,widgets,events);
     break;
    default: throw new InvalidDataException("Unsupported widget type: "+w.type);
   }
   if(w.hidden) widget.PrototypeVisible=false;
   if(w.rotation!=0) {
    Require(Math.Abs(w.rotation)<=360,"Rotation outside +/-360: "+w.id);
    Style(widget,PName.ROTATION,(double)w.rotation);
   }
   if(w.disabled) widget.Disabled=true;
   widgets.Add(w.id,widget);
   if(group!=null)members.Add(widget);
   events.Add(Tuple.Create((g4)widget,w.events));
  }
  finish();
 }
 static void Bind(g4 source,List<EventSpec> spec,Dictionary<string,kr> widgets,
  Dictionary<DynamicPanel,Dictionary<string,yf>> states,Dictionary<string,yo> pages) {
  var types=new Dictionary<string,IxEventType> {
   {"mouseEnter",IxEventType.OnMouseOver},{"mouseLeave",IxEventType.OnMouseOut},
   {"mouseDown",IxEventType.OnMouseDown},{"mouseUp",IxEventType.OnMouseUp},
   {"item",IxEventType.OnItemLoad},{"load",IxEventType.OnLoad},{"click",IxEventType.OnClick},{"swipeLeft",IxEventType.OnSwipeLeft},
   {"swipeRight",IxEventType.OnSwipeRight},{"drag",IxEventType.OnDrag},{"dragEnd",IxEventType.OnDragDrop},
   {"textChanged",IxEventType.OnTextChange},{"selectionChanged",IxEventType.OnSelectionChange},
   {"selectedChanged",IxEventType.OnSelectedChange},{"focus",IxEventType.OnFocus},
   {"lostFocus",IxEventType.OnLostFocus},{"panelStateChanged",IxEventType.OnPanelStateChange}
  };
  var bound=new HashSet<IxEventType>();
  var origin=(ki)source;
  foreach(var e in spec??new List<EventSpec>()) {
   IxEventType kind;
   Require(types.TryGetValue(e.eventType??"",out kind),"Unsupported event: "+e.eventType);
   bool gesture=e.eventType=="swipeLeft" || e.eventType=="swipeRight" || e.eventType=="drag" || e.eventType=="dragEnd";
   Require(!gesture || source is DynamicPanel,"Gesture events require a dynamic panel: "+e.eventType);
   Require(!(source is yo) || kind==IxEventType.OnLoad,"Pages support only the load event.");
   Require(kind!=IxEventType.OnItemLoad || source is Repeater,"item requires a repeater.");
   Require(!(source is Repeater) || kind==IxEventType.OnLoad || kind==IxEventType.OnItemLoad,"Repeater supports load and item events.");
   if(kind==IxEventType.OnTextChange) Require(source is TextBox || source is TextArea,"textChanged requires an input or textarea.");
   if(kind==IxEventType.OnSelectionChange) Require(source is ListObject,"selectionChanged requires a list widget.");
   if(kind==IxEventType.OnSelectedChange) Require(source is SelectionButton,"selectedChanged requires a checkbox or radio.");
   if(kind==IxEventType.OnFocus || kind==IxEventType.OnLostFocus)
    Require(source is PlainTextObject,"Focus events require an input or textarea.");
   if(kind==IxEventType.OnPanelStateChange) Require(source is DynamicPanel,"panelStateChanged requires a panel.");
   Require(bound.Add(kind),"Duplicate event: "+e.eventType);
   Require(e.cases!=null && e.cases.Count>0,"Event cases required.");
   var cases=new List<IxCase>();
   for(int index=0;index<e.cases.Count;index++) {
    var c=e.cases[index];
    Require(c.actions!=null && c.actions.Count>0,"Actions required for each case.");
    Expr condition=null;
    Require(c.withinX==null || c.condition==null,"Use withinX or condition, not both.");
    if(c.condition!=null) condition=BuildCondition(Owner(origin),c.condition,widgets);
    else if(c.withinX!=null) {
     Require(source is DynamicPanel && c.withinX.tolerance>=0,"withinX requires a panel and a nonnegative tolerance.");
     var owner=Owner(origin);
     condition=new BinaryExpr(owner,LogicalComparison.LessThanEqualTo,
      new StringLiteral(owner,"[[Math.abs(This.x - "+c.withinX.x.ToString(CultureInfo.InvariantCulture)+")]]",new fq(),null,null),
      new StringLiteral(owner,c.withinX.tolerance.ToString(CultureInfo.InvariantCulture),new fq(),null,null));
    } else Require(index==e.cases.Count-1 || e.cases[index+1].newIf,"An unconditional case must end its if group.");
    var actions=c.actions.Select(a=>Action(origin,a,widgets,states,pages)).ToArray();
    cases.Add(Case(origin,c.name??("Case "+(index+1)),condition,index==0||c.newIf,actions));
   }
   SetCases(source,kind,cases.ToArray());
  }
 }
 static bool ValidIdentifier(string name) {
  return name!=null && System.Text.RegularExpressions.Regex.IsMatch(name,@"^[A-Za-z_][A-Za-z0-9_]*$");
 }
 sealed class ExpressionScope : IScope {
  readonly fq locals;
  readonly mi globals;
  public ExpressionScope(fq locals,mi globals) { this.locals=locals; this.globals=globals; }
  public IVariable GetVarByName(string name) { return locals.GetVarByName(name)??globals.GetVarByName(name); }
 }
 static StringLiteral Value(ra owner,string value,List<LocalSpec> locals,Dictionary<string,kr> widgets) {
  return new StringLiteral(owner,value,ExpressionLocals(owner,value,locals,widgets),null,null);
 }
 static fq ExpressionLocals(ra owner,string value,List<LocalSpec> locals,Dictionary<string,kr> widgets) {
  Require(value!=null,"An expression or literal value is required.");
  var scope=new fq();
  var names=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
  foreach(var local in locals??new List<LocalSpec>()) {
   Require(local!=null && ValidIdentifier(local.name) && names.Add(local.name) && !Variables.ContainsKey(local.name),
    "Invalid or duplicate local variable name.");
   var target=Lookup(widgets,local.target,"local widget target");
   var path=new DiagramObjectPathLiteral(owner,PathFor(owner,target));
   Require(local.property==null || local.property=="text" || local.property=="selectedOption","Unknown local variable property: "+local.property);
   if(local.property=="selectedOption") Require(target is ListObject,"selectedOption requires a list widget.");
   var get=local.property=="selectedOption"?"GetSelectedOption":"GetWidgetText";
   scope.a(new er(local.name,new FCall(owner,get,new Expr[]{path})));
  }
  if(value.Contains("[[")) {
   var expressions=global::Evaluator.getSTOsForExpressions(value,new ExpressionScope(scope,VariableStore));
   Require(expressions.Any() && expressions.All(expr=>expr!=null && !(expr is ErrorSTO) &&
    expr.Type!=Axure.StringFunctionsParser.Type.Error),"Invalid Axure expression: "+value);
  }
  return scope;
 }
 static Expr BuildCondition(ra owner,ConditionSpec condition,Dictionary<string,kr> widgets) {
  var clauses=condition.all??condition.any;
  if(clauses!=null) {
   Require((condition.all==null || condition.any==null) && clauses.Count>0 && condition.op==null
    && condition.left==null && condition.right==null && condition.locals==null,"Invalid condition group.");
   var op=condition.all!=null?LogicalComparison.And:LogicalComparison.Or;
   return clauses.Select(c=>BuildCondition(owner,c,widgets)).Aggregate((a,b)=>new BinaryExpr(owner,op,a,b));
  }
  Require(condition.op!=null,"Condition requires an operator.");
  return new BinaryExpr(owner,Lookup(Comparisons(),condition.op,"comparison operator"),
   Value(owner,condition.left,condition.locals,widgets),Value(owner,condition.right,condition.locals,widgets));
 }
 static IxAction TextOrVariable(ki source,ActionSpec spec,Dictionary<string,kr> widgets) {
  var owner=Owner(source);
  var value=Value(owner,spec.value,spec.locals,widgets);
  if(spec.type=="setVariable") {
   var variable=Lookup(Variables,spec.target,"global variable");
   const string function="SetGlobalVariableValue";
   var action=new IxActionSetFunction(owner,function);
   action.ReplaceSubExpression(variable,new FCall(owner,function,new Expr[]{new GlobalVariableLiteral(owner,variable),value}));
   return action;
  }
  var widget=Lookup(widgets,spec.target,"text widget");
  if(spec.type=="setOption")
   Require(widget is ListObject,"setOption requires a list widget.");
  else Require(widget is PlainTextObject || widget is VectorShape,"setText requires a shape, text, input or textarea.");
  var path=PathFor(owner,widget);
  var literal=new DiagramObjectPathLiteral(owner,path);
  var isInput=widget is PlainTextObject;
  var set=spec.type=="setOption"?"SetSelectedOption":isInput?"SetWidgetFormText":"SetWidgetRichText";
  var change=new IxActionSetFunction(owner,set);
  var args=set=="SetWidgetRichText"?new Expr[]{literal,value,new BooleanLiteral(owner,true)}:new Expr[]{literal,value};
  change.ReplaceSubExpression(path,new FCall(owner,set,args));
  return change;
 }
 static IxAction Action(ki source,ActionSpec spec,Dictionary<string,kr> widgets,
  Dictionary<DynamicPanel,Dictionary<string,yf>> states,Dictionary<string,yo> pages) {
  if(spec.cells!=null) Require(spec.type=="add" || spec.type=="update","cells requires add or update.");
  if(spec.xExpr!=null) Require(spec.type=="moveTo" && !String.IsNullOrWhiteSpace(spec.xExpr),"xExpr requires moveTo and a value.");
  if(spec.type=="resize") {
   Require(spec.transition==null && spec.width>0 && spec.height>0 && spec.durationMs>=0 && spec.durationMs<=10000,"Invalid resize.");
   Require(new[]{"Swing","Linear","EaseOutBounce","EaseOutElastic"}.Contains(spec.easing??"Swing"),"Invalid resize easing.");
   var owner=Owner(source);
   var size=new IxSetWidgetSizeAction(owner,Durations){IxMap=InteractionMap((g4)source)};
   var path=PathFor(owner,Lookup(widgets,spec.target,"resize target"));
   size.AddPath(path);
   size.SetAnchor(path,"center");
   size.SetWidth(path,spec.width.ToString(CultureInfo.InvariantCulture),new fq());
   size.SetHeight(path,spec.height.ToString(CultureInfo.InvariantCulture),new fq());
   size.SetEasing(path,spec.durationMs==0?AnimationEasing.None:(AnimationEasing)Enum.Parse(typeof(AnimationEasing),spec.easing??"Swing"));
   size.SetDuration(path,spec.durationMs);
   return size;
  }
  Require(spec.easing==null && spec.width==0 && spec.height==0,"Width, height and easing require resize.");
  if(spec.transition!=null || spec.durationMs!=0) {
   Require(spec.durationMs>=1 && spec.durationMs<=10000,"Animation durationMs must be 1..10000.");
   bool state=spec.type=="setState" && spec.state!="stop";
   Require(state || spec.type=="show" || spec.type=="hide" || spec.type=="toggle","Unsupported transition action.");
   Require(new[]{"Fade","SlideLeft","SlideRight","SlideUp","SlideDown"}.Contains(spec.transition),"Invalid transition.");
   Require(spec.repeatMs==0 || spec.repeatMs>spec.durationMs,"Repeat must exceed duration.");
  }
  if(spec.yExpr!=null) Require(spec.type=="moveTo" && !String.IsNullOrWhiteSpace(spec.yExpr),"yExpr requires moveTo and a value.");
  if(spec.lightbox) Require(spec.type=="show","lightbox requires show.");
  if(spec.type=="check" || spec.type=="uncheck"){
   var owner=Owner(source);
   var selection=Lookup(widgets,spec.target,"selection target");
   Require(selection is SelectionButton,"check/uncheck requires a selection widget: "+spec.target);
   var path=PathFor(owner,selection);
   var a=new IxActionSetFunction(owner,"SetCheckState");
   a.ReplaceSubExpression(path,new FCall(owner,"SetCheckState",new Expr[]{new DiagramObjectPathLiteral(owner,path),new BooleanLiteral(owner,spec.type=="check")}));
   return a;
  }
  if(spec.type=="add" || spec.type=="update" || spec.type=="delete"){
   var owner=Owner(source);
   var rp=Lookup(widgets,spec.target,"repeater target") as Repeater;
   Require(rp!=null,"Data action requires a repeater: "+spec.target);
   if(spec.type=="delete") Require(spec.cells==null,"delete takes no cells.");
   else {
    Require(spec.cells!=null && spec.cells.Count==ColumnCounts[rp],"Provide one cell per column: "+spec.target);
    Require(spec.type=="add"?spec.cells.All(c=>c!=null):spec.cells.Any(c=>c!=null),"Invalid null cells: "+spec.target);
   }
   if(spec.type=="add") Require(spec.value==null,"add takes no rule.");
   else if(spec.value==null) {
    Repeater parent;
    Require(RowOwners.TryGetValue(source,out parent) && parent==rp,"Outside the target row provide a rule in value: "+spec.target);
   } else Require(spec.value.StartsWith("[[") && spec.value.EndsWith("]]") && spec.value.Length>4,"Expected [[rule]] for "+spec.target);
   var path=PathFor(owner,rp);
   var kind=spec.value==null?ItemSelectionType.This:ItemSelectionType.Rule;
   var map=InteractionMap((g4)source);
   if(spec.type=="delete"){
    var a=new IxDeleteItemsFromDataSetAction(owner){IxMap=map};
    a.AddPath(path); a.SetSelectionType(path,kind);
    if(spec.value!=null)a.SetRule(path,spec.value,ExpressionLocals(owner,spec.value,spec.locals,widgets));
    return a;
   }
   if(spec.type=="add"){
    var a=new IxAddItemsToDataSetAction(owner){IxMap=map}; a.AddPath(path);a.SetDataSet(path,rp.Data);
    var data=a.GetDataSet(path);
    data.a(0,false);
    for(int i=0;i<spec.cells.Count;i++)data.a(0,i,new gd(Value(owner,spec.cells[i],spec.locals,widgets)),false,false);
    a.UpdateDataSet(path,data);
    return a;
   }
   var u=new IxUpdateItemsInDataSetAction(owner){IxMap=map};
   u.AddPath(path);u.SetRepeater(path,rp);u.SetSelectionType(path,kind);
   if(spec.value!=null)u.SetRule(path,spec.value,ExpressionLocals(owner,spec.value,spec.locals,widgets));
   int row=0;
   for(int i=0;i<spec.cells.Count;i++){
    if(spec.cells[i]==null)continue;
    var col=(Guid)Call(rp.Data,typeof(j3),"a",typeof(Guid),new[]{typeof(int)},i);
    u.AddColumn(path,col);
    u.EditCell(path,row++,1,new gd(Value(owner,spec.cells[i],spec.locals,widgets)));
   }
   return u;
  }
  if(spec.type=="repeaterFilter" || spec.type=="removeRepeaterFilter") {
   var repeater=Lookup(widgets,spec.target,"repeater target") as Repeater;
   Require(repeater!=null,"Filter action requires a repeater: "+spec.target);
   var owner=Owner(source);
   var path=PathFor(owner,repeater);
   if(spec.type=="removeRepeaterFilter") {
    var remove=new IxRemoveFilterFromRepeaterAction(owner);
    remove.AddPath(path);
    remove.SetRemoveAll(path,spec.filterName==null);
    if(spec.filterName!=null) {
     Require(!String.IsNullOrWhiteSpace(spec.filterName),"Repeater filter name cannot be blank.");
     remove.SetFilterToRemove(path,spec.filterName);
    }
    return remove;
   }
   Require(!String.IsNullOrWhiteSpace(spec.filterName),"A repeater filter needs a name.");
   Require(spec.value!=null && spec.value.StartsWith("[[") && spec.value.EndsWith("]]"),
    "A repeater filter needs a Boolean Axure expression enclosed in [[ and ]].");
   var filter=new IxAddFilterToRepeaterAction(owner){IxMap=InteractionMap((g4)source)};
   filter.AddPath(path);
   filter.SetLabel(path,spec.filterName);
   filter.SetRemoveOtherFilters(path,spec.replaceFilters);
   filter.SetFilter(path,spec.value,ExpressionLocals(owner,spec.value,spec.locals,widgets));
   return filter;
  }
  if(spec.type=="repeaterPage") {
   var repeater=Lookup(widgets,spec.target,"repeater target") as Repeater;
   Require(repeater!=null && repeater.ItemsPerPage>0,"repeaterPage requires a paginated repeater: "+spec.target);
   var owner=Owner(source);
   var action=new IxSetRepeaterToPageAction(owner){IxMap=InteractionMap((g4)source)};
   var path=PathFor(owner,repeater);
   action.AddPath(path);
   switch(spec.page) {
    case "next": action.SetSetPageType(path,SetPageType.Next); break;
    case "previous": action.SetSetPageType(path,SetPageType.Previous); break;
    case "last": action.SetSetPageType(path,SetPageType.Last); break;
    case "first":
     action.SetSetPageType(path,SetPageType.Value);
     action.SetPageValue(path,"1",new fq());
     break;
    default: throw new InvalidDataException("Invalid repeater page: "+spec.page);
   }
   return action;
  }
  if(spec.type=="setText" || spec.type=="setVariable" || spec.type=="setOption") return TextOrVariable(source,spec,widgets);
  if(spec.type=="enable" || spec.type=="disable") {
   var enable=spec.type=="enable";
   var owner=Owner(source);
   var action=new IxEnableDisableWidgetsAction(owner,enable);
   var path=PathFor(owner,Lookup(widgets,spec.target,"widget target"));
   action.AddPath(path);
   action.SetEnable(path,enable);
   return action;
  }
  if(spec.type=="fireClick") {
   var owner=Owner(source);
   var action=new IxFireEventsAction(owner,false);
   var path=PathFor(owner,Lookup(widgets,spec.target,"click target"));
   action.AddPath(path);
   action.AddFiredEvent(path,IxEventType.OnClick);
   return action;
  }
  if(spec.type=="link") return Go(source,Lookup(pages,spec.target,"page target"));
  if(spec.type=="show" || spec.type=="hide" || spec.type=="toggle") {
   var owner=Owner(source);
   var mode=spec.type=="show"?FadeActionType.Show:spec.type=="hide"?FadeActionType.Hide:FadeActionType.Toggle;
   var fade=new IxFadeWidgetAction(owner,mode,Durations);
   var path=PathFor(owner,Lookup(widgets,spec.target,"widget target"));
   fade.AddPath(path);
   fade.SetFadeAction(path,mode);
   if(spec.transition!=null){
    var trans=(FadeEasingType)Enum.Parse(typeof(FadeEasingType),spec.transition);
    fade.SetEasing(path,trans); fade.SetEasingHide(path,trans);
    fade.SetAnimationShow(path,AnimationEasing.Swing); fade.SetAnimationHide(path,AnimationEasing.Swing);
    fade.SetDuration(path,spec.durationMs); fade.SetDurationHide(path,spec.durationMs);
   }
   if(spec.lightbox) {
    fade.SetShowType(path,ShowType.Lightbox);
    fade.SetLightbox(path,AxColor.FromArgb(105,0,0,0));
    fade.SetBringToFront(path,true);
   }
   return fade;
  }
  if(spec.type=="wait") {
   Require(spec.ms>0,"Wait ms must be positive.");
   return new IxWaitAction(Owner(source)){WaitTime=spec.ms};
  }
  if(spec.type=="moveX" || spec.type=="moveXY" || spec.type=="moveTo") {
   Require(source is kr,"Movement actions require a widget event.");
   var targetPanel=Lookup(widgets,spec.target,"widget target") as DynamicPanel;
   Require(targetPanel!=null,"Movement needs a panel: "+spec.target);
   var behavior=spec.type=="moveX"?MoveBehavior.DragX:spec.type=="moveXY"?MoveBehavior.Drag:MoveBehavior.Location;
   var positionY=spec.yExpr==null?null:Value(Owner(source),spec.yExpr,spec.locals,widgets);
   return Move(source,targetPanel,behavior,spec.x,spec.y,spec.animate,spec.minX,spec.maxX,spec.minY,spec.maxY,positionY,spec.xExpr==null?null:Value(Owner(source),spec.xExpr,spec.locals,widgets));
  }
  Require(spec.type=="setState","Unknown action: "+spec.type);
  Require(spec.repeatMs>=0,"repeatMs must be nonnegative.");
  var panel=(DynamicPanel)Lookup(widgets,spec.target,"widget target");
  switch(spec.state) {
   case "next": return State(source,panel,SetStateType.Next,spec.repeatMs,loop:spec.loop,skipFirst:spec.delayFirst,effect:spec);
   case "previous": return State(source,panel,SetStateType.Previous,spec.repeatMs,loop:spec.loop,skipFirst:spec.delayFirst,effect:spec);
   case "stop": return State(source,panel,SetStateType.Current);
   default: return State(source,panel,SetStateType.Diagram,specific:Lookup(states[panel],spec.state,"panel state"),effect:spec);
  }
 }
}
public class ProjectSpec {
 public string fontName {get;set;}
 public string title {get;set;}
 public List<PageSpec> pages {get;set;}
 public List<VariableSpec> variables {get;set;}
}
public class VariableSpec {
 public string name {get;set;}
 public string value {get;set;}
}
public class PageSpec {
 public string parent {get;set;}
 public string id {get;set;}
 public string name {get;set;}
 public int width {get;set;}
 public int height {get;set;}
 public string background {get;set;}
 public List<WidgetSpec> widgets {get;set;}
 public List<EventSpec> events {get;set;}
}
public class WidgetSpec {
 public string groupName {get;set;}
 public string type {get;set;}
 public string id {get;set;}
 public string name {get;set;}
 public int x {get;set;}
 public int y {get;set;}
 public int width {get;set;}
 public int height {get;set;}
 public string text {get;set;}
 public string shape {get;set;}
 public int fontSize {get;set;}
 public string color {get;set;}
 public string fill {get;set;}
 public string stroke {get;set;}
 public int rotation {get;set;}
 public int radius {get;set;}
 public string src {get;set;}
 public string placeholder {get;set;}
 public bool readOnly {get;set;}
 public string fontName {get;set;}
 public string alignment {get;set;}
 public int paddingX {get;set;}
 public string inputType {get;set;}
 public bool hidden {get;set;}
 public bool disabled {get;set;}
 public List<string> options {get;set;}
 public int selectedIndex {get;set;}
 public bool selected {get;set;}
 public string radioGroup {get;set;}
 public bool bold {get;set;}
 public bool center {get;set;}
 public bool scrollY {get;set;}
 public List<StateSpec> states {get;set;}
 public List<string> columns {get;set;}
 public List<List<string>> rows {get;set;}
 public List<WidgetSpec> widgets {get;set;}
 public string column {get;set;}
 public int itemsPerPage {get;set;}
 public int rowGap {get;set;}
 public List<EventSpec> events {get;set;}
}
public class StateSpec {
 public string id {get;set;}
 public string name {get;set;}
 public List<WidgetSpec> widgets {get;set;}
}
public class EventSpec {
 public string eventType {get;set;}
 public List<CaseSpec> cases {get;set;}
}
public class CaseSpec {
 public string name {get;set;}
 public WithinSpec withinX {get;set;}
 public ConditionSpec condition {get;set;}
 public bool newIf {get;set;}
 public List<ActionSpec> actions {get;set;}
}
public class ConditionSpec {
 public string left {get;set;}
 public string op {get;set;}
 public string right {get;set;}
 public List<LocalSpec> locals {get;set;}
 public List<ConditionSpec> all {get;set;}
 public List<ConditionSpec> any {get;set;}
}
public class LocalSpec {
 public string name {get;set;}
 public string target {get;set;}
 public string property {get;set;}
}
public class WithinSpec {
 public int x {get;set;}
 public int tolerance {get;set;}
}
public class ActionSpec {
 public List<string> cells {get;set;}
 public bool lightbox {get;set;}
 public string type {get;set;}
 public string target {get;set;}
 public string state {get;set;}
 public string page {get;set;}
 public string filterName {get;set;}
 public bool replaceFilters {get;set;}
 public int repeatMs {get;set;}
 public int ms {get;set;}
 public bool loop {get;set;}
 public bool delayFirst {get;set;}
 public int x {get;set;}
 public int y {get;set;}
 public bool animate {get;set;}
 public string transition {get;set;}
 public int width {get;set;}
 public int height {get;set;}
 public string easing {get;set;}
 public int durationMs {get;set;}
 public int? minX {get;set;}
 public int? maxX {get;set;}
 public int? minY {get;set;}
 public int? maxY {get;set;}
 public string xExpr {get;set;}
 public string yExpr {get;set;}
 public string value {get;set;}
 public List<LocalSpec> locals {get;set;}
}

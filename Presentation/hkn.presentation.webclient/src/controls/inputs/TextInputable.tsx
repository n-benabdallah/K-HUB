interface IProps {
  text: string;
}

export default function TextInputable(props: IProps) {
  return (
    <>
      <input 
        className='border-0 hover:border focus:border' 
        type='text' 
        value={props.text} />
    </>
  )
}